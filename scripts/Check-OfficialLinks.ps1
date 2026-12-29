# Run in a fresh PowerShell process so the compiled catalog always matches the source.
[CmdletBinding()]
param(
    [ValidateRange(2,60)][int]$TimeoutSeconds = 15,
    [ValidateRange(1,16)][int]$Parallel = 8,
    [ValidateRange(0,8760)][int]$EveryHours = 0,
    [string]$Report
)
if (!$Report) { $Report = Join-Path $PSScriptRoot '..\dist\dev\official-links.csv' }
$ErrorActionPreference = 'Stop'
if ($EveryHours) {
    # A new process reloads catalog changes. Ctrl+C stops the loop. No scheduled task.
    while ($true) {
        & powershell.exe -NoProfile -ExecutionPolicy Bypass -File $PSCommandPath -TimeoutSeconds $TimeoutSeconds -Parallel $Parallel -Report $Report
        Write-Host "Exit $LASTEXITCODE. Next check in $EveryHours hour(s). Press Ctrl+C to stop."
        Start-Sleep -Seconds (3600 * $EveryHours)
    }
}
Add-Type -AssemblyName System.Net.Http
Add-Type -TypeDefinition ([IO.File]::ReadAllText((Join-Path $PSScriptRoot '..\src\Catalog.cs')))
$handler = [Net.Http.HttpClientHandler]::new()
$handler.AllowAutoRedirect = $false
$handler.UseCookies = $false
$client = [Net.Http.HttpClient]::new($handler)
$client.Timeout = [TimeSpan]::FromSeconds($TimeoutSeconds)
$client.DefaultRequestHeaders.UserAgent.ParseAdd('NS-Catalog-Check/1.0')
$queue = [Collections.Generic.Queue[object]]::new()
$pending = [Collections.ArrayList]::new()
$results = [Collections.ArrayList]::new()

function Complete-Link($row, $state, $note) {
    [void]$results.Add([pscustomobject]@{
        CheckedUtc = [DateTime]::UtcNow.ToString('s') + 'Z'
        Name = $row.Name
        Status = $state
        HTTP = $row.Code
        URL = $row.Original
        Destination = $row.Url
        Note = $note
    })
}

function Start-Probe($row) {
    $uri = $row.Url -as [uri]
    if (!$uri -or !$uri.IsAbsoluteUri -or $uri.Scheme -ne 'https' -or $uri.UserInfo -or
        $uri.Port -ne 443 -or $uri.IsLoopback -or $uri.HostNameType -ne 'Dns') {
        Complete-Link $row 'Review' 'Invalid or non-HTTPS destination'
        return
    }
    $row.Code = 0
    $method = if ($row.Get) { [Net.Http.HttpMethod]::Get } else { [Net.Http.HttpMethod]::Head }
    $request = [Net.Http.HttpRequestMessage]::new($method, $uri)
    $task = $client.SendAsync($request, [Net.Http.HttpCompletionOption]::ResponseHeadersRead)
    [void]$pending.Add(@{Row=$row; Request=$request; Task=$task})
}

function Receive-Probe($job) {
    $row = $job.Row
    $response = $null
    try {
        $response = $job.Task.GetAwaiter().GetResult()
        $row.Code = [int]$response.StatusCode
        if ($row.Code -ge 200 -and $row.Code -lt 300) {
            Complete-Link $row 'OK' ''
        } elseif ($row.Code -in 301,302,303,307,308 -and $response.Headers.Location) {
            $current = [uri]$row.Url
            $next = [uri]::new($current, $response.Headers.Location)
            $row.Url = $next.AbsoluteUri
            $row.Hops++
            if (($next.Host -replace '^www\.','') -ne ($current.Host -replace '^www\.','')) {
                Complete-Link $row 'Review' 'Host changed, redirect not followed'
            } elseif ($row.Hops -gt 6) {
                Complete-Link $row 'Review' 'Too many redirects'
            } else { $queue.Enqueue($row) }
        } elseif (!$row.Get -and $row.Code -ne 429) {
            # Some sites reject HEAD. GET only the headers and dispose of the response.
            $row.Get = $true
            $queue.Enqueue($row)
        } elseif ($row.Code -in 404,410) {
            Complete-Link $row 'Broken' 'Not found or gone'
        } else {
            Complete-Link $row 'Review' 'HTTP error or access restriction'
        }
    } catch {
        $cause = $_.Exception.GetBaseException()
        if (!$row.Retried -and ($cause -is [OperationCanceledException] -or
            $cause -is [IO.IOException] -or $cause -is [Net.Sockets.SocketException])) {
            # Some servers reset HEAD connections. Recheck using headers-only GET.
            $row.Get = $true
            $row.Retried = $true
            $queue.Enqueue($row)
        } else {
            $reason = if ($cause -is [OperationCanceledException]) { 'Timeout' } else { $cause.GetType().Name }
            Complete-Link $row 'Review' $reason
        }
    } finally {
        if ($response) { $response.Dispose() }
        $job.Request.Dispose()
    }
}

try {
    foreach ($item in [NS.Catalog]::Downloads) {
        $queue.Enqueue(@{Name=$item.Name; Original=$item.Url; Url=$item.Url; Hops=0; Get=$false; Retried=$false})
    }
    while ($queue.Count -or $pending.Count) {
        while ($queue.Count -and $pending.Count -lt $Parallel) { Start-Probe $queue.Dequeue() }
        foreach ($job in @($pending | Where-Object { $_.Task.IsCompleted })) {
            $pending.Remove($job)
            Receive-Probe $job
        }
        if ($pending.Count) { Start-Sleep -Milliseconds 50 }
    }
} finally { $client.Dispose() }

if (!$results.Count -or $results.Count -ne [NS.Catalog]::Downloads.Length) { throw 'Incomplete catalog check' }
$Report = [IO.Path]::GetFullPath($Report)
[void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($Report))
$results | Sort-Object Name | Export-Csv -LiteralPath $Report -NoTypeInformation -Encoding UTF8
$results | Group-Object Status | Select-Object Name,Count | Format-Table
$results | Where-Object Status -ne 'OK' | Format-Table Name,HTTP,Note -AutoSize
Write-Host $Report
if ($results.Status -contains 'Broken') { exit 2 }
if ($results.Status -contains 'Review') { exit 1 }
exit 0
