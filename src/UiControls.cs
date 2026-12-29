using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace NS
{
    internal static class EmbeddedAssets
    {
        public static byte[] ReadBytes(string resourceName)
        {
            using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
            {
                if (s == null) return new byte[0];
                byte[] buf = new byte[s.Length];
                int offset = 0;
                while (offset < buf.Length)
                {
                    int n = s.Read(buf, offset, buf.Length - offset);
                    if (n <= 0) break;
                    offset += n;
                }
                return buf;
            }
        }

        public static readonly byte[] IconSvgBytes = ReadBytes("NS.ui.NS.svg");
    }

    internal static class AppWindowLauncher
    {
        public static string FindChromiumAppHost()
        {
            // 仅截图预览工具需要外部浏览器。
            string[] regKeys =
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\msedge.exe",
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe"
            };
            foreach (string rk in regKeys)
            {
                try
                {
                    using (RegistryKey k = Registry.LocalMachine.OpenSubKey(rk))
                    {
                        if (k != null)
                        {
                            string p = (k.GetValue(null) as string ?? "").Trim('"');
                            if (File.Exists(p)) return p;
                        }
                    }
                }
                catch { }
            }

            string[] fallbacks =
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Google\Chrome\Application\chrome.exe")
            };
            for (int i = 0; i < fallbacks.Length; i++)
            {
                if (File.Exists(fallbacks[i])) return fallbacks[i];
            }
            return "";
        }

    }

    internal static class MiniJson
    {
        public static string GetString(string json, string key)
        {
            if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key)) return "";
            string pattern = "\"" + key + "\"";
            int idx = json.IndexOf(pattern, StringComparison.Ordinal);
            if (idx < 0) return "";
            int colon = json.IndexOf(':', idx + pattern.Length);
            if (colon < 0) return "";
            int pos = colon + 1;
            while (pos < json.Length && char.IsWhiteSpace(json[pos])) pos++;
            if (pos >= json.Length) return "";

            if (json[pos] == '"')
            {
                pos++;
                var sb = new StringBuilder();
                while (pos < json.Length)
                {
                    char c = json[pos++];
                    if (c == '"') break;
                    if (c == '\\' && pos < json.Length)
                    {
                        char esc = json[pos++];
                        switch (esc)
                        {
                            case '"': sb.Append('"'); break;
                            case '\\': sb.Append('\\'); break;
                            case '/': sb.Append('/'); break;
                            case 'b': sb.Append('\b'); break;
                            case 'f': sb.Append('\f'); break;
                            case 'n': sb.Append('\n'); break;
                            case 'r': sb.Append('\r'); break;
                            case 't': sb.Append('\t'); break;
                            case 'u':
                                if (pos + 4 <= json.Length)
                                {
                                    int code;
                                    if (int.TryParse(json.Substring(pos, 4),
                                        System.Globalization.NumberStyles.HexNumber, null, out code))
                                    {
                                        sb.Append((char)code);
                                    }
                                    pos += 4;
                                }
                                break;
                            default: sb.Append(esc); break;
                        }
                    }
                    else sb.Append(c);
                }
                return sb.ToString();
            }

            int end = pos;
            while (end < json.Length && json[end] != ',' && json[end] != '}' && !char.IsWhiteSpace(json[end]))
                end++;
            string token = json.Substring(pos, end - pos);
            return token == "null" ? "" : token;
        }

        public static int GetInt(string json, string key, int defaultValue)
        {
            string s = GetString(json, key);
            int v;
            return int.TryParse(s, out v) ? v : defaultValue;
        }
    }

    // 超轻量本地回环内存服务端（支持 HTTP + SSE 实时进度流与窗口关闭自动检测）
    internal sealed class LocalUiServer : IDisposable
    {
        readonly TcpListener listener;
        readonly Func<string, string> rpcHandler;
        readonly Action onAllClientsClosed;
        readonly string token;
        readonly List<Stream> sseClients = new List<Stream>();
        readonly object sseLock = new object();
        volatile bool stopped;
        volatile bool hadClientConnected;
        DateTime lastDisconnectUtc = DateTime.MaxValue;

        public int Port { get; private set; }
        public string Token { get { return token; } }
        public string EntryUrl { get { return "http://127.0.0.1:" + Port + "/?token=" + token; } }
        public bool HasEverConnected { get { return hadClientConnected; } }

        public int ActiveClientCount
        {
            get { lock (sseLock) return sseClients.Count; }
        }

        public DateTime LastDisconnectUtc
        {
            get { lock (sseLock) return lastDisconnectUtc; }
        }

        public LocalUiServer(Func<string, string> handler, Action onClosed)
        {
            rpcHandler = handler;
            onAllClientsClosed = onClosed;
            token = Guid.NewGuid().ToString("N");
            listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            Port = ((IPEndPoint)listener.LocalEndpoint).Port;
            var acceptThread = new Thread(AcceptLoop) { IsBackground = true };
            acceptThread.Start();
        }

        public void BroadcastJson(string json)
        {
            byte[] frame = Encoding.UTF8.GetBytes("data: " + json + "\n\n");
            lock (sseLock)
            {
                for (int i = sseClients.Count - 1; i >= 0; i--)
                {
                    try
                    {
                        sseClients[i].Write(frame, 0, frame.Length);
                        sseClients[i].Flush();
                    }
                    catch
                    {
                        sseClients.RemoveAt(i);
                        if (sseClients.Count == 0) lastDisconnectUtc = DateTime.UtcNow;
                    }
                }
            }
        }

        void AcceptLoop()
        {
            while (!stopped)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(HandleClient, client);
                }
                catch
                {
                    if (stopped) break;
                }
            }
        }

        void HandleClient(object state)
        {
            var client = (TcpClient)state;
            NetworkStream ns = null;
            try
            {
                ns = client.GetStream();
                ns.ReadTimeout = 8000;
                var headerBytes = new MemoryStream();
                int b;
                int matchState = 0;
                while ((b = ns.ReadByte()) != -1)
                {
                    headerBytes.WriteByte((byte)b);
                    if (b == '\r' && (matchState == 0 || matchState == 2)) matchState++;
                    else if (b == '\n' && (matchState == 1 || matchState == 3)) matchState++;
                    else matchState = 0;
                    if (matchState == 4 || headerBytes.Length > 16384) break;
                }

                string headerText = Encoding.UTF8.GetString(headerBytes.ToArray());
                string[] lines = headerText.Split(new string[] { "\r\n" }, StringSplitOptions.None);
                if (lines.Length == 0) return;
                string[] reqParts = lines[0].Split(' ');
                if (reqParts.Length < 2) return;
                string method = reqParts[0];
                string rawPath = reqParts[1];

                int contentLen = 0;
                string reqToken = "";
                for (int i = 1; i < lines.Length; i++)
                {
                    if (lines[i].StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                        int.TryParse(lines[i].Substring(15).Trim(), out contentLen);
                    else if (lines[i].StartsWith("X-NS-Token:", StringComparison.OrdinalIgnoreCase))
                        reqToken = lines[i].Substring(11).Trim();
                }

                string pathOnly = rawPath;
                string queryToken = "";
                int qIdx = rawPath.IndexOf('?');
                if (qIdx >= 0)
                {
                    pathOnly = rawPath.Substring(0, qIdx);
                    string qs = rawPath.Substring(qIdx + 1);
                    foreach (string kv in qs.Split('&'))
                    {
                        if (kv.StartsWith("token=", StringComparison.Ordinal))
                            queryToken = kv.Substring(6);
                    }
                }

                string effectiveToken = !string.IsNullOrEmpty(reqToken) ? reqToken : queryToken;

                if (pathOnly == "/api/events")
                {
                    if (effectiveToken != token)
                    {
                        WriteResponse(ns, "403 Forbidden", "text/plain", Encoding.UTF8.GetBytes("Forbidden"));
                        return;
                    }
                    ns.ReadTimeout = Timeout.Infinite;
                    string sseHead = "HTTP/1.1 200 OK\r\n" +
                        "Content-Type: text/event-stream; charset=utf-8\r\n" +
                        "Cache-Control: no-cache\r\n" +
                        "Connection: keep-alive\r\n\r\n" +
                        "retry: 1000\n" +
                        "data: {\"type\":\"connected\"}\n\n";
                    byte[] hb = Encoding.UTF8.GetBytes(sseHead);
                    ns.Write(hb, 0, hb.Length);
                    ns.Flush();

                    lock (sseLock)
                    {
                        hadClientConnected = true;
                        sseClients.Add(ns);
                    }

                    // 阻塞读取直到前端窗口关闭导致 TCP 套接字 EOF
                    byte[] probe = new byte[16];
                    try
                    {
                        while (!stopped && ns.Read(probe, 0, probe.Length) > 0) { }
                    }
                    catch { }

                    lock (sseLock)
                    {
                        sseClients.Remove(ns);
                        if (sseClients.Count == 0) lastDisconnectUtc = DateTime.UtcNow;
                    }
                    return;
                }

                string body = "";
                if (contentLen > 0 && contentLen < 4 * 1024 * 1024)
                {
                    byte[] buf = new byte[contentLen];
                    int off = 0;
                    while (off < contentLen)
                    {
                        int r = ns.Read(buf, off, contentLen - off);
                        if (r <= 0) break;
                        off += r;
                    }
                    body = Encoding.UTF8.GetString(buf, 0, off);
                }

                if (pathOnly == "/api/close")
                {
                    if (effectiveToken == token)
                    {
                        lock (sseLock)
                        {
                            if (sseClients.Count <= 1) lastDisconnectUtc = DateTime.UtcNow;
                        }
                    }
                    WriteResponse(ns, "200 OK", "application/json", Encoding.UTF8.GetBytes("{\"ok\":true}"));
                    return;
                }

                if (method == "POST" && pathOnly == "/api/rpc")
                {
                    if (effectiveToken != token)
                    {
                        WriteResponse(ns, "403 Forbidden", "text/plain", Encoding.UTF8.GetBytes("Forbidden"));
                        return;
                    }
                    hadClientConnected = true;
                    string respJson = rpcHandler(body) ?? "{\"ok\":true}";
                    WriteResponse(ns, "200 OK", "application/json; charset=utf-8", Encoding.UTF8.GetBytes(respJson));
                    return;
                }

                if (pathOnly == "/icon.svg")
                {
                    WriteResponse(ns, "200 OK", "image/svg+xml", EmbeddedAssets.IconSvgBytes);
                    return;
                }

                string resName = "NS.ui.index.html";
                string mime = "text/html; charset=utf-8";
                if (pathOnly == "/styles.css") { resName = "NS.ui.styles.css"; mime = "text/css; charset=utf-8"; }
                else if (pathOnly == "/app.js") { resName = "NS.ui.app.js"; mime = "application/javascript; charset=utf-8"; }
                else if (pathOnly == "/favicon.ico") { resName = "NS.ui.NS.ico"; mime = "image/x-icon"; }

                byte[] payload = EmbeddedAssets.ReadBytes(resName);
                WriteResponse(ns, payload.Length > 0 ? "200 OK" : "404 Not Found", mime, payload);
            }
            catch { }
            finally
            {
                try { if (ns != null) ns.Dispose(); } catch { }
                try { client.Close(); } catch { }
            }
        }

        static void WriteResponse(Stream ns, string status, string contentType, byte[] body)
        {
            string head = "HTTP/1.1 " + status + "\r\n" +
                "Content-Type: " + contentType + "\r\n" +
                "Content-Length: " + body.Length + "\r\n" +
                "Cache-Control: no-store\r\n" +
                "Connection: close\r\n\r\n";
            byte[] hb = Encoding.ASCII.GetBytes(head);
            ns.Write(hb, 0, hb.Length);
            if (body.Length > 0) ns.Write(body, 0, body.Length);
        }

        public void Dispose()
        {
            stopped = true;
            try { listener.Stop(); } catch { }
            lock (sseLock)
            {
                for (int i = 0; i < sseClients.Count; i++)
                {
                    try { sseClients[i].Close(); } catch { }
                }
                sseClients.Clear();
            }
        }
    }
}
