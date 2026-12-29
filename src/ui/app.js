(() => {
  "use strict";

  const I18N = {
    zh: {
      brandSub: "环境扫描与诊断",
      navOverview: "环境概览",
      navHealth: "PATH 诊断",
      navCatalog: "官方下载",
      navAbout: "关于",
      detectingHardware: "读取硬件信息…",
      sysMemory: "内存",
      themeLight: "浅色",
      themeDark: "深色",
      overviewTitle: "开发环境",
      overviewSubtitle: "语言运行时、开发工具、数据库与科研环境",
      exportReport: "导出",
      expCopyMd: "复制 Markdown 摘要",
      expCopyMdSub: "粘贴到文档或工单",
      expSaveMd: "Markdown 报告",
      expSaveMdSub: ".md · 含硬件、环境与 PATH",
      expSaveJson: "JSON 数据",
      expSaveJsonSub: ".json · 完整原始字段",
      expSaveTxt: "纯文本清单",
      expSaveTxtSub: ".txt · 按技术栈分组",
      scanNow: "重新扫描",
      scanningNow: "正在扫描…",
      kpiEnvTotal: "已识别环境",
      kpiEnvSubWait: "正在扫描注册表、PATH 与磁盘…",
      kpiStackCount: "技术栈",
      kpiPathReady: "PATH 可用",
      kpiPathSub: "可在终端直接调用",
      kpiHealthScore: "健康分",
      kpiHealthJump: "查看 PATH 诊断",
      colEnvName: "名称",
      colCategory: "分类",
      colVersion: "版本",
      colInstallPath: "安装位置",
      colSources: "来源",
      colActions: "操作",
      emptyNoMatch: "没有匹配项",
      emptyNoMatchSub: "换个关键词或分类试试",
      resetFilter: "重置筛选",
      healthTitle: "系统与 PATH 诊断",
      healthSubtitle: "检测失效目录、重复条目与商店占位别名",
      refreshDiag: "刷新",
      sysSpecHeading: "系统与硬件",
      specOs: "系统",
      specCpu: "处理器",
      specHost: "主机 / 用户",
      specRam: "内存",
      specSelfMem: "NS 占用",
      diskHeading: "磁盘",
      envVarsHeading: "开发环境变量",
      envGuide: "配置教程",
      envConfigure: "配置",
      envVarsAllEmptyHint: "均未设置",
      envVarsSomeSetHint: "",
      pathDiagHeading: "PATH 条目",
      pfAll: "全部",
      pfIssues: "异常",
      pfMachine: "系统",
      pfUser: "用户",
      colPathStatus: "状态",
      colPathScope: "作用域",
      colPathDir: "目录",
      colPathTools: "工具",
      catalogTitle: "官方下载",
      catalogSubtitle: "常用开发环境优先，已安装项显示版本。",
      officialGuide: "官方安装指南",
      officialInstaller: "官方下载",
      aboutTitle: "关于 NS",
      aboutIntro: "识别本机开发环境，检查 PATH 中的失效目录和重复条目。",
      scScan: "重新扫描",
      scFind: "聚焦搜索框",
      scEsc: "关闭弹窗或菜单",
      aboutArchTitle: "扫描与操作",
      archPoint1Title: "本地扫描",
      archPoint1Desc: "扫描在本机完成，不上传结果，也不改写环境变量。",
      archPoint2Title: "合并重复记录",
      archPoint2Desc: "比对注册表、PATH 和安装目录，合并同一安装的多条记录。",
      archPoint3Title: "系统操作",
      archPoint3Desc: "“配置”打开 Windows 环境变量窗口。卸载前需确认，再启动系统登记的卸载程序。",
      statusReady: "就绪",
      telScan: "耗时",
      telMem: "内存",
      detVersion: "版本",
      detPathStatus: "PATH",
      detInstallDir: "安装目录",
      detExePath: "可执行文件",
      detSources: "识别来源",
      detUninstallCmd: "卸载命令",
      openPath: "打开",
      copyBtn: "复制",
      runUninstaller: "卸载…",
      openWebsite: "官网 ↗",
      revealExplorer: "定位文件",
      confirmUninstallTitle: "启动官方卸载程序？",
      confirmUninstallNote: "NS 只调用系统登记的卸载程序，不会直接删除文件。",
      cancelBtn: "取消",
      confirmRunUninstall: "继续卸载",
      allCategories: "全部",
      unknownVer: "未知",
      notRecorded: "未记录",
      srcRegistry: "注册表",
      srcFolder: "目录",
      btnLocate: "打开",
      btnDetail: "详情",
      btnSite: "官网",
      inPathYes: "✓ 已加入",
      inPathNo: "未加入",
      installedBadge: "✓ 已安装",
      statusValid: "正常",
      statusMissing: "目录不存在",
      statusDuplicate: "重复",
      statusAlias: "商店别名",
      scopeMachine: "系统",
      scopeUser: "用户",
      sysCoreDir: "系统核心",
      toolsUnit: "个",
      searchPlaceholderEnv: "搜索名称、版本或路径",
      searchPlaceholderPath: "过滤目录",
      searchPlaceholderCat: "搜索名称、分类或网址"
    },
    en: {
      brandSub: "Environment Scanner",
      navOverview: "Environments",
      navHealth: "PATH Health",
      navCatalog: "Downloads",
      navAbout: "About",
      detectingHardware: "Reading hardware…",
      sysMemory: "RAM",
      themeLight: "Light",
      themeDark: "Dark",
      overviewTitle: "Environments",
      overviewSubtitle: "Runtimes, dev tools, databases and scientific suites",
      exportReport: "Export",
      expCopyMd: "Copy Markdown summary",
      expCopyMdSub: "Paste into docs or issues",
      expSaveMd: "Markdown report",
      expSaveMdSub: ".md · hardware, tools & PATH",
      expSaveJson: "JSON data",
      expSaveJsonSub: ".json · full raw fields",
      expSaveTxt: "Plain text",
      expSaveTxtSub: ".txt · grouped by stack",
      scanNow: "Rescan",
      scanningNow: "Scanning…",
      kpiEnvTotal: "Environments",
      kpiEnvSubWait: "Scanning registry, PATH & disks…",
      kpiStackCount: "Stacks",
      kpiPathReady: "In PATH",
      kpiPathSub: "Callable in terminal",
      kpiHealthScore: "Health",
      kpiHealthJump: "View PATH health",
      colEnvName: "Name",
      colCategory: "Category",
      colVersion: "Version",
      colInstallPath: "Location",
      colSources: "Source",
      colActions: "Actions",
      emptyNoMatch: "No matches",
      emptyNoMatchSub: "Try another keyword or category",
      resetFilter: "Reset filters",
      healthTitle: "System & PATH Health",
      healthSubtitle: "Missing folders, duplicates and Store stubs",
      refreshDiag: "Refresh",
      sysSpecHeading: "System",
      specOs: "OS",
      specCpu: "CPU",
      specHost: "Host / User",
      specRam: "Memory",
      specSelfMem: "NS usage",
      diskHeading: "Disks",
      envVarsHeading: "Developer variables",
      envGuide: "Setup guide",
      envConfigure: "Configure",
      envVarsAllEmptyHint: "None set",
      envVarsSomeSetHint: "",
      pathDiagHeading: "PATH entries",
      pfAll: "All",
      pfIssues: "Issues",
      pfMachine: "Machine",
      pfUser: "User",
      colPathStatus: "Status",
      colPathScope: "Scope",
      colPathDir: "Directory",
      colPathTools: "Tools",
      catalogTitle: "Downloads",
      catalogSubtitle: "Common development tools first. Installed versions are marked.",
      officialGuide: "Installation guide",
      officialInstaller: "Official download",
      aboutTitle: "About NS",
      aboutIntro: "Find local development environments and check PATH for missing or duplicate folders.",
      scScan: "Rescan",
      scFind: "Focus search",
      scEsc: "Close dialog or menu",
      aboutArchTitle: "How NS works",
      archPoint1Title: "Local scan",
      archPoint1Desc: "Scanning runs locally without uploading results or editing environment variables.",
      archPoint2Title: "Duplicate detection",
      archPoint2Desc: "NS compares the registry, PATH and install folders to group records for the same installation.",
      archPoint3Title: "Windows actions",
      archPoint3Desc: "Configure opens Windows Environment Variables. Uninstall starts the registered uninstaller after confirmation.",
      statusReady: "Ready",
      telScan: "Scan",
      telMem: "RAM",
      detVersion: "Version",
      detPathStatus: "PATH",
      detInstallDir: "Install directory",
      detExePath: "Executable",
      detSources: "Sources",
      detUninstallCmd: "Uninstall command",
      openPath: "Open",
      copyBtn: "Copy",
      runUninstaller: "Uninstall…",
      openWebsite: "Website ↗",
      revealExplorer: "Reveal file",
      confirmUninstallTitle: "Run official uninstaller?",
      confirmUninstallNote: "NS only launches the registered uninstaller and never deletes files directly.",
      cancelBtn: "Cancel",
      confirmRunUninstall: "Uninstall",
      allCategories: "All",
      unknownVer: "Unknown",
      notRecorded: "Not recorded",
      srcRegistry: "Registry",
      srcFolder: "Folder",
      btnLocate: "Open",
      btnDetail: "Details",
      btnSite: "Site",
      inPathYes: "✓ In PATH",
      inPathNo: "Not in PATH",
      installedBadge: "✓ Installed",
      statusValid: "Valid",
      statusMissing: "Missing",
      statusDuplicate: "Duplicate",
      statusAlias: "Store stub",
      scopeMachine: "Machine",
      scopeUser: "User",
      sysCoreDir: "System core",
      toolsUnit: "tools",
      searchPlaceholderEnv: "Search name, version or path",
      searchPlaceholderPath: "Filter directories",
      searchPlaceholderCat: "Search name, category or URL"
    }
  };

  const CAT_TRANSLATE_EN = {
    "开发工具": "Dev Tools",
    "AI 与 IDE": "AI & IDEs",
    "数据库": "Databases",
    "其他": "Other"
  };

  // 全量 18 种技术栈分类双主题高对比度配色（无一遗漏）
  const CATEGORY_PALETTE = {
    "Python":     { bgL: "#e3f1ff", fgL: "#12559e", bgD: "#132b47", fgD: "#80c2ff", bar: "#2b82d9" },
    "JavaScript": { bgL: "#fef2d6", fgL: "#875300", bgD: "#38290b", fgD: "#fbd06b", bar: "#e5a50a" },
    "C#/.NET":    { bgL: "#efe8ff", fgL: "#592ac0", bgD: "#291c4a", fgD: "#c4abff", bar: "#7c4dff" },
    "AI 与 IDE":  { bgL: "#dff6f2", fgL: "#086857", bgD: "#10352e", fgD: "#5eead0", bar: "#14b897" },
    "其他": { bgL: "#e2f5e8", fgL: "#146932", bgD: "#12341f", fgD: "#72e59c", bar: "#24a153" },
    "数据库":     { bgL: "#e5ecff", fgL: "#2146b3", bgD: "#16244d", fgD: "#94b4ff", bar: "#3d68e0" },
    "C/C++":      { bgL: "#e5eff7", fgL: "#1c5273", bgD: "#162c3b", fgD: "#86ccf5", bar: "#2d7fb3" },
    "R":          { bgL: "#e4f0fb", fgL: "#185387", bgD: "#142b40", fgD: "#82c4fc", bar: "#2979c2" },
    "开发工具":   { bgL: "#eaeff2", fgL: "#334754", bgD: "#1f2a30", fgD: "#b8ccd8", bar: "#647d8c" },
    "Java":       { bgL: "#fdebe3", fgL: "#963912", bgD: "#3b1d12", fgD: "#ffb08e", bar: "#e05d26" },
    "Kotlin":     { bgL: "#f3e8ff", fgL: "#6b21a8", bgD: "#2e1945", fgD: "#d8b4fe", bar: "#9333ea" },
    "Scala":      { bgL: "#fee2e2", fgL: "#991b1b", bgD: "#3b1619", fgD: "#fca5a5", bar: "#dc2626" },
    "Go":         { bgL: "#dff6fa", fgL: "#0a6273", bgD: "#103138", fgD: "#70e3fa", bar: "#00acc1" },
    "Rust":       { bgL: "#fae9e1", fgL: "#873514", bgD: "#381c11", fgD: "#f7ab88", bar: "#c95628" },
    "Dart":       { bgL: "#e0f2fe", fgL: "#0369a1", bgD: "#112d42", fgD: "#7dd3fc", bar: "#0284c7" },
    "PHP":        { bgL: "#ede9fe", fgL: "#4c1d95", bgD: "#241d47", fgD: "#c4b5fd", bar: "#6d28d9" },
    "Ruby":       { bgL: "#ffe4e6", fgL: "#9f1239", bgD: "#3b1522", fgD: "#fda4af", bar: "#e11d48" },
    "Lua":        { bgL: "#e0e7ff", fgL: "#3730a3", bgD: "#1b214a", fgD: "#a5b4fc", bar: "#4f46e5" },
    "Perl":       { bgL: "#f1f5f9", fgL: "#334155", bgD: "#1e293b", fgD: "#cbd5e1", bar: "#475569" }
  };

  const state = {
    lang: "zh",
    activeView: "overview",
    report: null,
    envCat: "ALL",
    envQuery: "",
    pathFilter: "all",
    pathQuery: "",
    catalogCat: "ALL",
    catalogQuery: "",
    activeItem: null,
    pendingUninstallItem: null,
    envVarsInitialized: false
  };

  const collator = new Intl.Collator(undefined, { numeric: true, sensitivity: "base" });
  const urlParams = new URLSearchParams(location.search);
  const desktop = location.origin === "https://ns.invalid" && window.chrome?.webview;
  const sessionToken = urlParams.get("token") || "";

  // ==================== 原生宿主通信桥 ====================
  async function sendHost(payload) {
    if (!desktop && !sessionToken) return;
    const scanning = payload.cmd === "scan";
    if (scanning) {
      if (document.getElementById("btn-scan").disabled) return;
      setScanningUi(true);
      setStatus(t("scanningNow"));
    }
    if (desktop) {
      desktop.postMessage(JSON.stringify(payload));
      return;
    }
    const controller = new AbortController();
    const timer = setTimeout(() => controller.abort(), 30000);
    try {
      const response = await fetch("/api/rpc", {
        method: "POST",
        headers: { "Content-Type": "application/json", "X-NS-Token": sessionToken },
        body: JSON.stringify(payload),
        signal: controller.signal
      });
      if (!response.ok) throw new Error("HTTP " + response.status);
      const msg = await response.json();
      if (msg.type) handleHostMessage(msg);
    } catch (error) {
      const text = state.lang === "en" ? "Request failed. Retry or reopen NS." : "请求失败，请重试或重新打开 NS。";
      if (scanning) setStatus(text);
      showToast("error", text);
      console.error(error);
    } finally {
      clearTimeout(timer);
      if (scanning) setScanningUi(false);
    }
  }

  function connectEventStream() {
    if (!sessionToken) return;
    const es = typeof EventSource === "undefined" ? null : new EventSource(`/api/events?token=${encodeURIComponent(sessionToken)}`);
    if (es) es.addEventListener("message", (ev) => {
      try {
        const msg = JSON.parse(ev.data);
        if (msg.type) handleHostMessage(msg);
      } catch {}
    });
    window.addEventListener("pagehide", () => {
      if (es) es.close();
      if (navigator.sendBeacon) {
        navigator.sendBeacon(`/api/close?token=${encodeURIComponent(sessionToken)}`, "{}");
      }
    });
  }

  function handleHostMessage(msg) {
    switch (msg.type) {
      case "scanError":
        setScanningUi(false);
        setStatus(msg.message || "Scan failed");
        showToast("error", msg.message || "Scan failed");
        break;
      case "scanResult":
        setScanningUi(false);
        if (msg.data) applyScanReport(msg.data);
        break;
      case "toast":
        showToast(msg.level || "info", msg.message || "");
        break;
    }
  }

  // ==================== 国际化与深浅色主题管理 ====================
  function t(key) {
    return (I18N[state.lang] && I18N[state.lang][key]) || I18N.zh[key] || key;
  }

  function catName(raw) {
    if (state.lang === "en" && CAT_TRANSLATE_EN[raw]) return CAT_TRANSLATE_EN[raw];
    return raw || "";
  }

  function updateThemeButtonText() {
    const resolved = getResolvedTheme();
    const labelEl = document.getElementById("theme-btn-label");
    if (labelEl) {
      labelEl.textContent = resolved === "dark" ? t("themeDark") : t("themeLight");
    }
  }

  function applyI18n() {
    document.documentElement.lang = state.lang === "en" ? "en" : "zh-CN";
    for (const el of document.querySelectorAll("[data-i18n]")) {
      const k = el.getAttribute("data-i18n");
      el.textContent = t(k);
    }
    document.getElementById("env-search-input").placeholder = t("searchPlaceholderEnv");
    document.getElementById("path-search-input").placeholder = t("searchPlaceholderPath");
    document.getElementById("catalog-search-input").placeholder = t("searchPlaceholderCat");
    document.getElementById("lang-btn-label").textContent = state.lang === "en" ? "中文" : "EN";
    updateThemeButtonText();

    for (const btn of document.querySelectorAll(".nav-item")) {
      btn.title = btn.querySelector(".nav-label").textContent;
    }
    const en = state.lang === "en";
    for (const [id, label] of [
      ["env-smaller", en ? "Zoom out" : "缩小变量卡片"],
      ["env-reset", en ? "Reset zoom" : "恢复原始大小"],
      ["env-larger", en ? "Zoom in" : "放大变量卡片"],
      ["btn-theme-toggle", en ? "Toggle theme" : "切换深浅色主题"],
      ["btn-lang-toggle", en ? "Switch language" : "切换界面语言"]
    ]) {
      const btn = document.getElementById(id);
      btn.title = label;
      btn.setAttribute("aria-label", label);
    }

    const table = document.getElementById("env-table");
    table.style.setProperty("--col-2", `"${t("colCategory")}"`);
    table.style.setProperty("--col-3", `"${t("colVersion")}"`);
    table.style.setProperty("--col-4", `"${t("colInstallPath")}"`);
    table.style.setProperty("--col-5", `"${t("colSources")}"`);

    if (state.report) {
      renderAll();
      updateScanStatus(state.report);
    }
  }

  const darkMql = window.matchMedia("(prefers-color-scheme: dark)");

  function getResolvedTheme() {
    const meta = document.querySelector('meta[name="color-scheme"]');
    const val = meta ? meta.content : "light dark";
    if (val === "dark" || val === "light") return val;
    return darkMql.matches ? "dark" : "light";
  }

  function syncResolvedThemeAttr() {
    const resolved = getResolvedTheme();
    document.documentElement.setAttribute("data-resolved-theme", resolved);
    const themeMeta = document.querySelector('meta[name="theme-color"]');
    if (themeMeta) {
      themeMeta.content = resolved === "dark" ? "#0e1016" : "#f5f6fa";
    }
    updateThemeButtonText();
  }

  function toggleTheme() {
    const currentRendered = getResolvedTheme();
    const target = currentRendered === "dark" ? "light" : "dark";
    const systemScheme = darkMql.matches ? "dark" : "light";
    const meta = document.querySelector('meta[name="color-scheme"]');

    if (target === systemScheme) {
      try { localStorage.removeItem("ns-color-scheme"); } catch {}
      meta.content = "light dark";
    } else {
      try { localStorage.setItem("ns-color-scheme", target); } catch {}
      meta.content = target;
    }
    syncResolvedThemeAttr();
  }

  darkMql.addEventListener("change", syncResolvedThemeAttr);

  // ==================== 视图切换 ====================
  function switchView(viewName) {
    if (state.activeView === viewName) return;
    state.activeView = viewName;
    for (const btn of document.querySelectorAll(".nav-item[data-nav]")) {
      const active = btn.dataset.nav === viewName;
      if (active) btn.setAttribute("aria-current", "page");
      else btn.removeAttribute("aria-current");
    }
    for (const view of document.querySelectorAll(".spa-view")) {
      const isTarget = view.id === `view-${viewName}`;
      view.classList.toggle("is-inactive", !isTarget);
      if (isTarget) {
        view.removeAttribute("inert");
      } else {
        view.setAttribute("inert", "");
      }
    }
  }

  // ==================== 渲染核心数据 ====================
  function applyScanReport(report) {
    const isFirstLoad = !state.report;
    if (isFirstLoad && report.defaultLang) {
      state.lang = report.defaultLang === "en" ? "en" : "zh";
      applyI18n();
    }
    state.report = report;
    renderAll();

    if (isFirstLoad) {
      const initView = urlParams.get("view");
      if (initView && ["overview", "health", "catalog", "about"].includes(initView)) {
        switchView(initView);
      }
      if (urlParams.get("modal") === "detail" && report.items && report.items.length > 0) {
        openDetailDialog(report.items[0]);
      }
    }

    updateScanStatus(report);
    if (desktop) desktop.postMessage("rendered");
  }

  function updateScanStatus(report) {
    const msg = state.lang === "en"
      ? `Scan complete · ${report.items.length} environments`
      : `扫描完成 · ${report.items.length} 个环境`;
    setStatus(msg);
  }

  function renderAll() {
    const r = state.report;
    if (!r) return;

    const sys = r.system || {};
    document.getElementById("nav-count-env").textContent = String(r.items.length);
    document.getElementById("nav-count-catalog").textContent = String((r.catalog || []).length);

    const issueCount = (r.pathEntries || []).filter((p) => p.status !== "Valid").length;
    const issueBadge = document.getElementById("nav-count-issues");
    issueBadge.textContent = String(issueCount);
    issueBadge.hidden = issueCount === 0;

    document.getElementById("sidebar-host-name").textContent = sys.machineName || "LOCALHOST";
    document.getElementById("sidebar-cpu-name").textContent = sys.cpuName
      ? `${sys.cpuName} (${sys.cpuCores}C)`
      : "";
    document.getElementById("sidebar-mem-text").textContent = `${sys.memUsedPct || 0}%`;
    const sideMemBar = document.getElementById("sidebar-mem-bar");
    sideMemBar.style.setProperty("--pct", `${sys.memUsedPct || 0}%`);
    sideMemBar.classList.toggle("is-high", (sys.memUsedPct || 0) >= 85);

    document.getElementById("tel-ms-val").textContent = `${r.elapsedMs} ms`;
    document.getElementById("tel-mem-val").textContent = `${sys.procMemMB || "--"} MB`;

    renderOverviewKpis(r, issueCount);
    renderCategoryPills(r);
    renderEnvironmentTable(r);
    renderHealthView(r, issueCount);
    renderCatalogView(r);
  }

  function renderOverviewKpis(r, issueCount) {
    const items = r.items;
    document.getElementById("kpi-total-count").textContent = String(items.length);
    const multiSrc = items.filter((i) => (i.sources || []).length >= 2).length;
    document.getElementById("kpi-total-sub").textContent = state.lang === "en"
      ? `${multiSrc} verified by multiple sources`
      : `${multiSrc} 项多源确认`;

    const catCounts = new Map();
    for (const item of items) {
      catCounts.set(item.language, (catCounts.get(item.language) || 0) + 1);
    }
    document.getElementById("kpi-lang-count").textContent = String(catCounts.size);

    const stackBar = document.getElementById("kpi-stack-bar");
    stackBar.replaceChildren();
    const sortedCats = [...catCounts.entries()].sort((a, b) => b[1] - a[1]);
    for (const [cat, cnt] of sortedCats) {
      const seg = document.createElement("div");
      seg.className = "stack-seg";
      const pal = CATEGORY_PALETTE[cat];
      seg.style.background = pal ? pal.bar : "var(--brand)";
      seg.style.flex = String(cnt);
      stackBar.appendChild(seg);
    }

    const inPathCnt = items.filter((i) => i.inPath).length;
    document.getElementById("kpi-inpath-count").textContent = `${inPathCnt} / ${items.length}`;
    const pct = items.length > 0 ? Math.round((inPathCnt * 100) / items.length) : 0;
    document.getElementById("kpi-inpath-sub").textContent = state.lang === "en"
      ? `${pct}% callable in terminal`
      : `${pct}% 可在终端直接调用`;

    document.getElementById("kpi-health-val").textContent = String(r.healthScore);
    document.getElementById("kpi-health-sub").textContent = issueCount > 0
      ? (state.lang === "en" ? `${issueCount} PATH issues` : `${issueCount} 项 PATH 异常`)
      : (state.lang === "en" ? "PATH is clean" : "PATH 无异常");
  }

  function setCatVars(el, language) {
    const pal = CATEGORY_PALETTE[language] || CATEGORY_PALETTE["开发工具"];
    el.style.setProperty("--cat-light-bg", pal.bgL);
    el.style.setProperty("--cat-light-fg", pal.fgL);
    el.style.setProperty("--cat-dark-bg", pal.bgD);
    el.style.setProperty("--cat-dark-fg", pal.fgD);
  }

  function renderCategoryPills(r) {
    const host = document.getElementById("env-category-pills");
    const counts = new Map();
    for (const it of r.items) counts.set(it.language, (counts.get(it.language) || 0) + 1);
    const ordered = [...counts.entries()].sort((a, b) => b[1] - a[1]);
    ordered.unshift(["ALL", r.items.length]);
    if (!counts.has(state.envCat)) state.envCat = "ALL";

    host.replaceChildren();
    for (const [cat, cnt] of ordered) {
      const label = cat === "ALL" ? t("allCategories") : catName(cat);
      host.appendChild(makeFilterChip(label, cnt, state.envCat === cat, () => {
        state.envCat = cat;
        renderCategoryPills(r);
        renderEnvironmentTable(r);
      }));
    }
  }

  function makeFilterChip(label, count, selected, onClick) {
    const btn = document.createElement("button");
    btn.type = "button";
    btn.className = "chip" + (selected ? " is-selected" : "");
    btn.setAttribute("aria-pressed", String(selected));
    const spanText = document.createElement("span");
    spanText.textContent = label;
    const spanCnt = document.createElement("span");
    spanCnt.className = "chip-count";
    spanCnt.textContent = String(count);
    btn.append(spanText, spanCnt);
    btn.addEventListener("click", onClick);
    return btn;
  }

  function monogram(name) {
    if (!name) return "N";
    if (name.startsWith(".NET")) return ".N";
    if (name === "Visual Studio Code") return "VS";
    if (name === "Visual Studio") return "VS";
    if (name === "C/C++") return "C+";
    const words = name.split(/[\s-]+/).filter(Boolean);
    if (words.length >= 2) return (words[0][0] + words[1][0]).toUpperCase();
    return name.slice(0, 2).toUpperCase();
  }

  function renderEnvironmentTable(r) {
    const tbody = document.getElementById("env-tbody");
    const q = state.envQuery.trim().toLowerCase();

    const filtered = r.items.filter((it) => {
      if (state.envCat !== "ALL" && it.language !== state.envCat) return false;
      if (!q) return true;
      return (
        (it.name && it.name.toLowerCase().includes(q)) ||
        (it.language && it.language.toLowerCase().includes(q)) ||
        catName(it.language).toLowerCase().includes(q) ||
        (it.version && it.version.toLowerCase().includes(q)) ||
        (it.path && it.path.toLowerCase().includes(q)) ||
        (it.source && it.source.toLowerCase().includes(q))
      );
    });

    tbody.replaceChildren();
    const emptyEl = document.getElementById("env-empty-state");
    const regionEl = document.getElementById("env-table-region");

    if (filtered.length === 0) {
      regionEl.hidden = true;
      emptyEl.hidden = false;
      document.getElementById("env-empty-title").textContent = t("emptyNoMatch");
      document.getElementById("env-empty-desc").textContent = t("emptyNoMatchSub");
      document.getElementById("btn-reset-env-filter").hidden = false;
      return;
    }

    regionEl.hidden = false;
    emptyEl.hidden = true;

    const frag = document.createDocumentFragment();
    for (const item of filtered) {
      const tr = document.createElement("tr");

      // 列 1：环境名称
      const th = document.createElement("th");
      th.scope = "row";
      th.dataset.value = item.name;
      const mainDiv = document.createElement("div");
      mainDiv.className = "env-cell-main";

      const avatar = document.createElement("div");
      avatar.className = "env-avatar";
      avatar.setAttribute("aria-hidden", "true");
      avatar.textContent = monogram(item.name);
      setCatVars(avatar, item.language);

      const nameWrap = document.createElement("div");
      nameWrap.className = "env-name-wrap";
      const nameBtn = document.createElement("button");
      nameBtn.type = "button";
      nameBtn.className = "env-name-btn";
      nameBtn.textContent = nameBtn.title = item.name;
      nameBtn.addEventListener("click", () => openDetailDialog(item));
      nameWrap.appendChild(nameBtn);

      if (item.inPath) {
        const pTag = document.createElement("span");
        pTag.className = "path-ready-tag";
        pTag.textContent = "PATH";
        nameWrap.appendChild(pTag);
      }

      mainDiv.append(avatar, nameWrap);
      th.appendChild(mainDiv);

      // 列 2：技术栈分类
      const tdCat = document.createElement("td");
      tdCat.className = "col-env-cat";
      tdCat.dataset.value = catName(item.language);
      const catPill = document.createElement("span");
      catPill.className = "cat-pill";
      setCatVars(catPill, item.language);
      const dot = document.createElement("span");
      dot.className = "cat-dot";
      dot.setAttribute("aria-hidden", "true");
      const catTxt = document.createElement("span");
      catTxt.textContent = catName(item.language);
      catPill.append(dot, catTxt);
      tdCat.appendChild(catPill);

      // 列 3：版本号
      const tdVer = document.createElement("td");
      tdVer.className = "col-env-ver";
      tdVer.dataset.value = item.version || "0";
      const verSpan = document.createElement("span");
      verSpan.className = "ver-badge" + (item.version ? "" : " ver-badge-muted");
      verSpan.textContent = verSpan.title = item.version || t("unknownVer");
      tdVer.appendChild(verSpan);

      // 列 4：安装位置
      const tdPath = document.createElement("td");
      tdPath.className = "col-env-path";
      tdPath.dataset.value = item.path || "";
      const pathBox = document.createElement("div");
      pathBox.className = "path-cell-box";
      const pathSpan = document.createElement("span");
      pathSpan.className = "path-text" + (item.path ? "" : " path-text-empty");
      pathSpan.textContent = pathSpan.title = item.path || t("notRecorded");
      pathBox.appendChild(pathSpan);

      if (item.path) {
        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = "mini-action-btn";
        btn.disabled = !item.dirExists;
        btn.textContent = t("openPath");
        btn.setAttribute("aria-label", t("openPath") + " " + item.name);
        btn.addEventListener("click", () => openInstallFolder(item));
        pathBox.appendChild(btn);
      }
      tdPath.appendChild(pathBox);

      // 列 5：多来源融合徽章
      const tdSrc = document.createElement("td");
      tdSrc.className = "col-env-src";
      const srcWrap = document.createElement("div");
      srcWrap.className = "source-tags";
      const srcs = item.sources && item.sources.length ? item.sources : ["Local"];
      for (const s of srcs) {
        const st = document.createElement("span");
        st.className = "src-tag" + (s === "Registry" ? " src-tag-reg" : s === "PATH" ? " src-tag-path" : "");
        st.textContent = s === "Registry" ? t("srcRegistry") : s === "Folder" ? t("srcFolder") : s;
        srcWrap.appendChild(st);
      }
      tdSrc.appendChild(srcWrap);

      // 列 6：快捷操作按钮
      const tdAct = document.createElement("td");
      tdAct.className = "col-env-act";
      const actWrap = document.createElement("div");
      actWrap.className = "row-actions";

      const btnSite = document.createElement("button");
      btnSite.type = "button";
      btnSite.className = "row-btn";
      btnSite.disabled = !item.url;
      btnSite.textContent = t("btnSite");
      btnSite.setAttribute("aria-label", `${t("openWebsite")} ${item.name}`);
      btnSite.addEventListener("click", () => {
        sendHost({ cmd: "openUrl", url: item.url });
      });

      const btnDet = document.createElement("button");
      btnDet.type = "button";
      btnDet.className = "row-btn";
      btnDet.textContent = t("btnDetail");
      btnDet.setAttribute("aria-label", `${t("btnDetail")} ${item.name}`);
      btnDet.addEventListener("click", () => openDetailDialog(item));

      if (item.url) actWrap.appendChild(btnSite);
      actWrap.appendChild(btnDet);
      tdAct.appendChild(actWrap);

      tr.append(th, tdCat, tdVer, tdPath, tdSrc, tdAct);
      frag.appendChild(tr);
    }
    tbody.appendChild(frag);

    const activeSortTh = document.querySelector("#env-table thead th[aria-sort]");
    if (activeSortTh) {
      applySortToDom(activeSortTh, activeSortTh.getAttribute("aria-sort"), false);
    }
  }

  // ==================== 可排序表格 ====================
  function sortByHeaderButton(button) {
    const th = button.closest("th");
    if (!th) return;
    const table = document.getElementById("env-table");
    const direction = th.getAttribute("aria-sort") === "ascending" ? "descending" : "ascending";
    for (const header of table.tHead.rows[0].cells) {
      header.removeAttribute("aria-sort");
    }
    th.setAttribute("aria-sort", direction);
    applySortToDom(th, direction, true);
  }

  function applySortToDom(th, direction, announce) {
    const table = document.getElementById("env-table");
    const tbody = table.tBodies[0];
    const rows = [...tbody.rows];
    if (rows.length <= 1) return;

    const index = th.cellIndex;
    const factor = direction === "ascending" ? 1 : -1;
    const keyed = rows.map((row) => ({
      row,
      val: row.cells[index].dataset.value ?? row.cells[index].textContent.trim()
    }));

    keyed.sort((a, b) => factor * collator.compare(a.val, b.val));

    const canMoveBefore = typeof tbody.moveBefore === "function";
    for (const item of keyed) {
      if (canMoveBefore) tbody.moveBefore(item.row, null);
      else tbody.appendChild(item.row);
    }

    if (announce) {
      const announcer = document.getElementById("sr-announcer");
      announcer.textContent = `Sorted by ${th.textContent.trim()}, ${direction}, ${rows.length} rows`;
    }
  }

  // ==================== 视图 2：系统与 PATH 诊断渲染 ====================
  function renderHealthView(r, issueCount) {
    const sys = r.system || {};
    document.getElementById("spec-os-val").textContent = `${sys.osName || "Windows"} · Build ${sys.osBuild || ""} (${sys.arch || ""})`;
    document.getElementById("spec-cpu-val").textContent = `${sys.cpuName || "--"} · ${sys.cpuCores || 0} ${state.lang === "en" ? "threads" : "线程"}`;
    document.getElementById("spec-host-val").textContent = `${sys.machineName || "--"} / ${sys.userName || "--"}`;

    const totalGB = sys.totalMemMB ? (sys.totalMemMB / 1024).toFixed(1) : "--";
    const usedGB = sys.totalMemMB ? ((sys.totalMemMB - sys.availMemMB) / 1024).toFixed(1) : "--";
    document.getElementById("spec-ram-val").textContent = `${usedGB} / ${totalGB} GB (${sys.memUsedPct || 0}%)`;
    const ramBar = document.getElementById("spec-ram-bar");
    ramBar.style.setProperty("--pct", `${sys.memUsedPct || 0}%`);
    ramBar.classList.toggle("is-high", (sys.memUsedPct || 0) >= 85);

    document.getElementById("spec-ns-mem").textContent = `${sys.procMemMB || "--"} MB`;

    // 磁盘分区
    const diskBox = document.getElementById("disk-list-container");
    diskBox.replaceChildren();
    for (const d of sys.disks || []) {
      const wrap = document.createElement("div");
      wrap.className = "disk-item";
      const top = document.createElement("div");
      top.className = "disk-row-top";
      const nameEl = document.createElement("span");
      nameEl.className = "disk-name mono-num";
      nameEl.textContent = d.label ? `${d.name} (${d.label})` : d.name;
      const spaceEl = document.createElement("span");
      spaceEl.className = "disk-space mono-num";
      spaceEl.textContent = state.lang === "en"
        ? `${d.freeGB} / ${d.totalGB} GB free`
        : `可用 ${d.freeGB} / ${d.totalGB} GB`;
      top.append(nameEl, spaceEl);

      const bar = document.createElement("div");
      bar.className = "mini-bar";
      const fill = document.createElement("div");
      fill.className = "mini-bar-fill" + (d.usedPct >= 85 ? " is-high" : "");
      fill.style.setProperty("--pct", `${d.usedPct}%`);
      bar.appendChild(fill);
      wrap.append(top, bar);
      diskBox.appendChild(wrap);
    }

    // 核心开发环境变量：无已配置变量且用户未手动点开时默认折叠，节省首屏高度
    const vars = r.envVars || [];
    const configuredCount = vars.filter((v) => v.exists).length;
    document.getElementById("env-vars-active-badge").textContent = `${configuredCount} / ${vars.length}`;
    document.getElementById("env-vars-hint").textContent = configuredCount === 0
      ? t("envVarsAllEmptyHint")
      : t("envVarsSomeSetHint");

    const detailsEl = document.getElementById("env-vars-details");
    if (!state.envVarsInitialized) {
      state.envVarsInitialized = true;
      detailsEl.open = configuredCount > 0;
    }

    const varsGrid = document.getElementById("env-vars-container");
    varsGrid.replaceChildren();
    const sortedVars = [...vars].sort((a, b) => Number(b.exists) - Number(a.exists));
    for (const ev of sortedVars) {
      const card = document.createElement("div");
      card.className = "env-var-chip" + (ev.exists ? "" : " is-unset");
      const top = document.createElement("div");
      top.className = "env-var-top";
      const kSpan = document.createElement("span");
      kSpan.className = "env-var-key";
      kSpan.textContent = ev.key;

      const stSpan = document.createElement("span");
      if (!ev.exists) {
        stSpan.className = "chip-count";
        stSpan.textContent = state.lang === "en" ? "Not Set" : "未设置";
      } else if (ev.pathValid) {
        stSpan.className = "pill-ok";
        stSpan.textContent = ev.scope || "OK";
      } else {
        stSpan.className = "pill-warn";
        stSpan.textContent = state.lang === "en" ? "Invalid Path" : "路径失效";
      }
      top.append(kSpan, stSpan);

      const vSpan = document.createElement("div");
      vSpan.className = "env-var-val";
      vSpan.textContent = vSpan.title = ev.exists ? ev.value : "—";
      card.append(top, vSpan);
      varsGrid.appendChild(card);
    }

    // PATH 计数与表格
    const entries = r.pathEntries || [];
    document.getElementById("pf-count-all").textContent = String(entries.length);
    document.getElementById("pf-count-issues").textContent = String(issueCount);
    document.getElementById("pf-count-machine").textContent = String(entries.filter((p) => p.scope === "Machine").length);
    document.getElementById("pf-count-user").textContent = String(entries.filter((p) => p.scope === "User").length);

    renderPathTable(entries);
  }

  function renderPathTable(entries) {
    const tbody = document.getElementById("path-tbody");
    tbody.replaceChildren();
    const q = state.pathQuery.trim().toLowerCase();

    const filtered = entries.filter((p) => {
      if (state.pathFilter === "issues" && p.status === "Valid") return false;
      if (state.pathFilter === "Machine" && p.scope !== "Machine") return false;
      if (state.pathFilter === "User" && p.scope !== "User") return false;
      if (q && !(p.expanded || "").toLowerCase().includes(q) && !(p.raw || "").toLowerCase().includes(q)) {
        return false;
      }
      return true;
    });

    const frag = document.createDocumentFragment();
    for (const p of filtered) {
      const tr = document.createElement("tr");

      const tdSt = document.createElement("td");
      tdSt.className = "col-path-status";
      const badge = document.createElement("span");
      if (p.status === "Valid") {
        badge.className = "pill-ok";
        badge.textContent = t("statusValid");
      } else if (p.status === "Missing") {
        badge.className = "pill-danger";
        badge.textContent = t("statusMissing");
      } else if (p.status === "Duplicate") {
        badge.className = "pill-warn";
        badge.textContent = t("statusDuplicate");
      } else {
        badge.className = "pill-info";
        badge.textContent = t("statusAlias");
      }
      tdSt.appendChild(badge);

      const tdScope = document.createElement("td");
      tdScope.className = "col-path-scope";
      const scSpan = document.createElement("span");
      scSpan.className = "src-tag";
      scSpan.textContent = p.scope === "Machine" ? t("scopeMachine") : t("scopeUser");
      tdScope.appendChild(scSpan);

      const tdDir = document.createElement("td");
      tdDir.className = "col-path-dir";
      const code = document.createElement("code");
      code.className = "path-dir-code";
      code.textContent = p.expanded;
      tdDir.appendChild(code);

      const tdTools = document.createElement("td");
      tdTools.className = "col-path-tools mono-num";
      if (p.status === "Missing") {
        tdTools.textContent = "—";
      } else if (p.toolCount < 0) {
        tdTools.textContent = t("sysCoreDir");
      } else {
        tdTools.textContent = `${p.toolCount} ${t("toolsUnit")}`;
      }

      const tdAct = document.createElement("td");
      tdAct.className = "col-path-act";
      const actBox = document.createElement("div");
      actBox.className = "row-actions";

      const btnCopy = document.createElement("button");
      btnCopy.type = "button";
      btnCopy.className = "row-btn";
      btnCopy.textContent = t("copyBtn");
      btnCopy.addEventListener("click", () => sendHost({ cmd: "copy", text: p.expanded, label: "PATH" }));

      const btnOpen = document.createElement("button");
      btnOpen.type = "button";
      btnOpen.className = "row-btn";
      btnOpen.disabled = p.status === "Missing";
      btnOpen.textContent = t("btnLocate");
      btnOpen.addEventListener("click", () => sendHost({ cmd: "openDir", path: p.expanded, exePath: "" }));

      actBox.append(btnCopy, btnOpen);
      tdAct.appendChild(actBox);

      tr.append(tdSt, tdScope, tdDir, tdTools, tdAct);
      frag.appendChild(tr);
    }
    tbody.appendChild(frag);
  }

  // ==================== 视图 3：官方下载中心渲染 ====================
  // 下载中心按常用技术栈组织，保留原始语言用于检索，不更改概览与扫描结果。
  const downloadGroups = [
    "Python", "JavaScript", "Java", "C#/.NET", "C/C++", "Go", "Rust", "PHP",
    "AI 与 IDE", "数据库", "开发工具", "其他"
  ];
  const otherDownloads = new Set([
    "FFmpeg", "Windows Terminal", "PowerShell 7", "Ollama", "LM Studio", "Azure Data Studio"
  ]);
  const downloadPriority = new Map([
    "Python", "Node.js", "Git", "Visual Studio Code", "Java JDK", ".NET SDK",
    "TypeScript", "Docker Desktop", "PostgreSQL", "Visual Studio", "MySQL", "Go",
    "Vue.js", "React", "Vite", "PyTorch", "JupyterLab", "Rust", "PHP",
    "CMake", "LLVM/Clang", "MinGW-w64", "Android Studio", "IntelliJ IDEA", "PyCharm",
    "npm", "pip", "nvm-windows", "Spring Boot", "SQL Server", "GitHub Desktop",
    "Codex CLI", "Claude Code", "GitHub Copilot"
  ].map((name, index) => [name, index]));

  function downloadGroup(p) {
    return !otherDownloads.has(p.name) && downloadGroups.includes(p.language) ? p.language : "其他";
  }

  function downloadLabel(group) {
    return group === "JavaScript" ? "JS / TS" : catName(group);
  }

  function renderCatalogView(r) {
    const catalog = r.catalog || [];
    const installedMap = new Map();
    for (const it of r.items || []) {
      const key = it.name.toLowerCase();
      if (!installedMap.has(key)) installedMap.set(key, it);
    }

    const catCounts = new Map();
    for (const item of catalog) {
      const group = downloadGroup(item);
      catCounts.set(group, (catCounts.get(group) || 0) + 1);
    }
    if (!catCounts.has(state.catalogCat)) state.catalogCat = "ALL";
    const pillHost = document.getElementById("catalog-category-pills");
    pillHost.replaceChildren();
    for (const group of ["ALL", ...downloadGroups]) {
      const count = group === "ALL" ? catalog.length : catCounts.get(group);
      if (group !== "ALL" && !count) continue;
      const label = group === "ALL" ? t("allCategories") : downloadLabel(group);
      pillHost.appendChild(makeFilterChip(label, count, state.catalogCat === group, () => {
        state.catalogCat = group;
        renderCatalogView(r);
      }));
    }

    const q = state.catalogQuery.trim().toLowerCase();
    const list = catalog
      .filter((p) => {
        const group = downloadGroup(p);
        if (state.catalogCat !== "ALL" && group !== state.catalogCat) return false;
        if (!q) return true;
        // 单独输入 R 时避免所有含 r 的域名都匹配。
        if (q === "r") return p.language === "R";
        return [p.name, p.language, downloadLabel(group), group, p.keywords, p.url, ...(p.exes || [])]
          .some(value => value && value.toLowerCase().includes(q));
      })
      .sort((a, b) => {
        const exact = Number(b.name.toLowerCase() === q) - Number(a.name.toLowerCase() === q);
        if (exact) return exact;
        const other = Number(downloadGroup(a) === "其他") - Number(downloadGroup(b) === "其他");
        if (!q && other) return other;
        const priority = (downloadPriority.get(a.name) ?? downloadPriority.size)
          - (downloadPriority.get(b.name) ?? downloadPriority.size);
        if (priority) return priority;
        const installed = Number(installedMap.has(b.name.toLowerCase())) - Number(installedMap.has(a.name.toLowerCase()));
        return installed || collator.compare(a.name, b.name);
      });

    const grid = document.getElementById("catalog-cards-grid");
    grid.replaceChildren();
    const frag = document.createDocumentFragment();
    for (const prod of list) {
      const group = downloadGroup(prod);
      const card = document.createElement("article");
      card.className = "catalog-card";

      const top = document.createElement("div");
      top.className = "catalog-card-top";
      const idGroup = document.createElement("div");
      idGroup.className = "catalog-card-id";
      const av = document.createElement("div");
      av.className = "env-avatar";
      av.textContent = monogram(prod.name);
      setCatVars(av, group);

      const titleCol = document.createElement("div");
      titleCol.className = "catalog-title-col";
      const nameDiv = document.createElement("div");
      nameDiv.className = "catalog-name";
      nameDiv.textContent = nameDiv.title = prod.name;
      const catSpan = document.createElement("span");
      catSpan.className = "cat-pill";
      setCatVars(catSpan, group);
      const dot = document.createElement("span");
      dot.className = "cat-dot";
      dot.setAttribute("aria-hidden", "true");
      const catTxt = document.createElement("span");
      catTxt.textContent = downloadLabel(group);
      catSpan.append(dot, catTxt);

      titleCol.append(nameDiv, catSpan);
      idGroup.append(av, titleCol);
      top.appendChild(idGroup);

      const inst = installedMap.get(prod.name.toLowerCase());
      if (inst) {
        top.title = inst.version || "";
        const badge = document.createElement("span");
        badge.className = "pill-ok mono-num";
        badge.textContent = inst.version ? `✓ ${inst.version}` : t("installedBadge");
        top.appendChild(badge);
      }

      const urlDiv = document.createElement("div");
      urlDiv.className = "catalog-url";
      urlDiv.textContent = urlDiv.title = prod.url;

      const foot = document.createElement("div");
      foot.className = "catalog-card-foot";
      const exeHint = document.createElement("span");
      exeHint.className = "kpi-foot mono-num";
      exeHint.textContent = prod.guide ? t("officialGuide") : prod.exes?.[0] || t("officialInstaller");

      const openBtn = document.createElement("button");
      openBtn.type = "button";
      openBtn.className = "row-btn";
      openBtn.textContent = t("openWebsite");
      openBtn.setAttribute("aria-label", t("openWebsite") + " " + prod.name);
      openBtn.addEventListener("click", () => sendHost({ cmd: "openUrl", url: prod.url }));

      foot.append(exeHint, openBtn);
      card.append(top, urlDiv, foot);
      frag.appendChild(card);
    }
    grid.appendChild(frag);
  }

  // ==================== 原生 <dialog> 详情与卸载确认 ====================
  function openInstallFolder(item) {
    if (item && item.dirExists && item.path) sendHost({ cmd: "openDir", path: item.path });
  }

  function openDetailDialog(item) {
    state.activeItem = item;
    const dlg = document.getElementById("detail-dialog");
    const av = document.getElementById("detail-avatar");
    av.textContent = monogram(item.name);
    setCatVars(av, item.language);

    document.getElementById("detail-dialog-title").textContent = item.name;
    const badges = document.getElementById("detail-badges");
    badges.replaceChildren();
    const catPill = document.createElement("span");
    catPill.className = "cat-pill";
    setCatVars(catPill, item.language);
    const dot = document.createElement("span");
    dot.className = "cat-dot";
    const catTxt = document.createElement("span");
    catTxt.textContent = catName(item.language);
    catPill.append(dot, catTxt);
    badges.appendChild(catPill);

    document.getElementById("detail-version").textContent = item.version || t("unknownVer");
    document.getElementById("detail-inpath").textContent = item.inPath ? t("inPathYes") : t("inPathNo");
    document.getElementById("detail-path").textContent = item.path || t("notRecorded");
    const openPath = document.getElementById("btn-detail-open-path");
    openPath.hidden = !item.path;
    openPath.disabled = !item.dirExists;

    const exeRow = document.getElementById("detail-exe-row");
    exeRow.hidden = !item.exePath;
    document.getElementById("detail-exe").textContent = item.exePath || "";

    document.getElementById("detail-source").textContent = item.source || "";

    const unRow = document.getElementById("detail-uninstall-row");
    unRow.hidden = !item.hasUninstall;
    document.getElementById("detail-uninstall").textContent = item.uninstall || "";

    document.getElementById("btn-detail-uninstall").hidden = !item.hasUninstall;
    document.getElementById("btn-detail-website").hidden = !item.url;
    document.getElementById("btn-detail-open-dir").hidden = !item.exePath;

    dlg.showModal();
    dlg.scrollTop = 0;
  }

  function promptUninstall(item) {
    if (!item || !item.hasUninstall) return;
    state.pendingUninstallItem = item;
    const dlg = document.getElementById("uninstall-dialog");
    document.getElementById("uninstall-confirm-desc").textContent = state.lang === "en"
      ? `Will run the registered uninstaller for ${item.name}${item.version ? " " + item.version : ""}:`
      : `将运行 ${item.name}${item.version ? " " + item.version : ""} 的登记卸载命令：`;
    document.getElementById("uninstall-confirm-cmd").textContent = item.uninstall;
    dlg.showModal();
  }

  // ==================== 报告生成 ====================
  function buildMarkdownReport() {
    const r = state.report;
    if (!r) return "";
    const sys = r.system || {};
    const lines = [
      `# NS 本地环境扫描与诊断报告`,
      ``,
      `- **生成时间**: \`${r.scannedAt}\` (扫描耗时 \`${r.elapsedMs} ms\`)`,
      `- **操作系统**: ${sys.osName} (Build \`${sys.osBuild}\`, ${sys.arch})`,
      `- **处理器**: ${sys.cpuName} (${sys.cpuCores} 逻辑核心)`,
      `- **物理内存**: ${sys.totalMemMB} MB (已用 ${sys.memUsedPct}%)`,
      `- **环境健康分**: **${r.healthScore} / 100**`,
      ``,
      `## 本地开发环境 (${r.items.length} 项)`,
      ``,
      `| 分类 | 环境名称 | 版本 | PATH 就绪 | 安装位置 | 识别来源 |`,
      `| :--- | :--- | :--- | :--- | :--- | :--- |`
    ];
    for (const it of r.items) {
      lines.push(`| ${it.language} | **${it.name}** | \`${it.version || "-"}\` | ${it.inPath ? "✓" : "-"} | \`${it.path || "-"}\` | ${(it.sources || []).join("+")} |`);
    }

    const issues = (r.pathEntries || []).filter((p) => p.status !== "Valid");
    lines.push(``, `## PATH 环境变量体检 (总计 ${(r.pathEntries || []).length} 条，待关注 ${issues.length} 条)`, ``);
    if (issues.length === 0) {
      lines.push(`- ✓ 所有 PATH 目录均正常有效，无悬空或重复配置。`);
    } else {
      for (const p of issues) {
        lines.push(`- **[${p.status}]** (${p.scope}): \`${p.expanded}\``);
      }
    }
    return lines.join("\n");
  }

  function buildTextReport() {
    const r = state.report;
    if (!r) return "";
    const lines = [
      `NS 本地环境诊断清单 (${r.scannedAt})`,
      `操作系统: ${r.system.osName} | CPU: ${r.system.cpuName} | 扫描耗时: ${r.elapsedMs} ms`,
      `================================================================`
    ];
    let cur = "";
    for (const it of r.items) {
      if (it.language !== cur) {
        cur = it.language;
        lines.push(``, `[${cur}]`);
      }
      lines.push(`  - ${it.name} (${it.version || "未标注"}) | ${it.path || "未记录"} | ${it.inPath ? "PATH已生效" : "未入PATH"}`);
    }
    return lines.join("\n");
  }

  function setScanningUi(active) {
    const btn = document.getElementById("btn-scan");
    btn.disabled = active;
    document.getElementById("btn-rescan-health").disabled = active;
    btn.classList.toggle("is-scanning", active);
    document.getElementById("btn-scan-text").textContent = active ? t("scanningNow") : t("scanNow");
  }

  function setStatus(text) {
    document.getElementById("status-message").textContent = text;
  }

  function showToast(level, message) {
    if (!message) return;
    const host = document.getElementById("toast-container");
    const item = document.createElement("div");
    item.className = "toast-item";
    item.dataset.level = level;
    const dot = document.createElement("span");
    dot.className = "toast-dot";
    const txt = document.createElement("span");
    txt.textContent = message;
    item.append(dot, txt);
    host.appendChild(item);
    setTimeout(() => { item.remove(); }, 3400);
  }

  // ==================== 事件初始化 ====================
  function positionExportPopover() {
    const expPopover = document.getElementById("export-popover");
    const expTrigger = document.getElementById("btn-export-trigger");
    if (!expPopover || !expTrigger) return;
    const rect = expTrigger.getBoundingClientRect();
    const popWidth = 256;
    const left = Math.max(12, Math.min(window.innerWidth - popWidth - 12, rect.right - popWidth));
    expPopover.style.top = `${rect.bottom + 6}px`;
    expPopover.style.left = `${left}px`;
  }

  // 命令仅用于教程展示。NS 不执行命令，也不代用户修改配置。
  const guideSteps = [
    ["1. 先判断要不要改", "1. Decide whether you need a change",
      "“未设置”只表示 NS 没读到这项变量。很多工具能自己找到默认目录，安装程序也可能已经把命令目录加进 Path。还有些变量只在激活某个项目时才出现。0 / 14 表示这 14 项都没读到，也不需要逐个补齐。程序能正常用，就先别改。",
      "Not set means NS did not find a value. Tools can use defaults, installers can add commands to Path, and some variables exist only in an active project. Even 0 / 14 can be normal."],
    ["2. 打开命令提示符，先试一次", "2. Test first in Command Prompt",
      "按住 Win 键再按 R，松开后输入 cmd，按回车。下面以 Java 开发为例，每行输完按一次回车。只用 Python 的话，试 python --version 即可，不用跟着改 Java。",
      "Press Win + R, type cmd and press Enter. For Java development, enter each command on its own line. For Python, try python --version instead and skip the Java example.",
      ["java -version", "javac -version"]],
    ["3. 看结果再决定", "3. Read the result",
      "两条都显示需要的版本，项目也能运行，就到此为止。若项目明确提示缺少 JAVA_HOME，再按下文填写。若提示“不是内部或外部命令”，先找安装目录。java 能运行而 javac 找不到，也可能只装了运行环境或 Path 没指向编译器。",
      "Stop if the versions are correct and your project works. Set JAVA_HOME if your build asks for it. A command not found means you should locate the installation first. If only java works, the compiler may be missing or outside Path."],
    ["4. 找到真正的 JDK 文件夹", "4. Locate the actual JDK",
      "JDK 是开发 Java 程序用的工具包，javac 是其中的编译器。关掉教程，去“环境概览”搜索 Java JDK，点安装位置旁的“打开”。也可以按 Win + E 用资源管理器找到安装目录。进入 bin，看能否找到 javac.exe（隐藏扩展名时显示 javac）。找不到时先核对 JDK 是否装好。填变量不能安装软件。",
      "Search for Java JDK in Overview and open its folder, or browse with Win + E. Look for javac.exe in bin. It may appear as javac. If missing, check that a JDK is installed. A variable cannot install it."],
    ["5. 复制正确的路径", "5. Copy the correct folder",
      "在含 javac.exe 的 bin 文件夹里按 Alt + ↑，回到上一级。按 Alt + D 选中地址栏，再按 Ctrl + C 复制。把它粘贴到记事本单独一行，标为“新目录”，以免下一步备份覆盖剪贴板。若文件在 D:\\Java\\jdk-21\\bin\\javac.exe，应复制 D:\\Java\\jdk-21。示例盘符和版本请换成你自己的。",
      "From the bin folder containing javac.exe press Alt + Up, then Alt + D and Ctrl + C. Save this path on a separate line in Notepad before copying anything else. If the file is D:\\Java\\jdk-21\\bin\\javac.exe, copy D:\\Java\\jdk-21. Your drive and version can differ."],
    ["6. 打开设置，先备份", "6. Back up before editing",
      "点“配置”可打开设置。想边读边操作，就保留教程窗口，按 Win + R，输入 sysdm.cpl，按回车，点“高级”再点“环境变量”。上半区是当前用户，下半区是系统。分别记下两处 JAVA_HOME 的原值，原来没有就记“无”。选中 Path 点“编辑”，按顺序保存每一行，再点“取消”返回。备份只保存在本机。",
      "Close this guide and click Configure. Alternatively run sysdm.cpl with Win + R and select Advanced → Environment Variables. Note JAVA_HOME in both the upper user and lower system lists, including if absent. Edit Path, privately record all rows in order and click Cancel."],
    ["7. 填写 JAVA_HOME", "7. Set JAVA_HOME",
      "环境变量分成两栏。“变量名”告诉软件查哪一项，“变量值”告诉它去哪里找文件。只给自己使用就选上半区。已有 JAVA_HOME 时选中它点“编辑”，没有才点“新建”。变量名填 JAVA_HOME。点“变量值”框，确认已备份，回到记事本只复制“新目录”的路径，再在变量值里按 Ctrl + A 全选，按 Ctrl + V 粘贴。不要加引号、等号、bin 或文件名。点“确定”。若系统里已有正确值，不必再建一份。",
      "Use the upper list for your account. Edit an existing JAVA_HOME or choose New. Enter JAVA_HOME as the name and paste the actual JDK root as the value. Omit quotes, equals signs, bin and the file name. Click OK. Skip this if the system value is already correct."],
    ["8. 需要在终端用命令时再改 Path", "8. Edit Path only if commands need it",
      "Path 是 Windows 查找命令的文件夹列表。在用户变量中选 Path → 编辑。检查是否已有该 JDK 的 bin。没有就点列表右侧“新建”，单独填一行 %JAVA_HOME%\\bin，保留两个百分号。若完全没有用户 Path，返回上半区新建名为 Path 的变量，值填这一行。逐层点“确定”保存。",
      "Path lists folders Windows searches for commands. Edit your user Path. If the JDK bin is missing, choose New in the list and add %JAVA_HOME%\\bin on its own line, including both percent signs. If no user Path exists, create it with that value. Confirm each window with OK."],
    ["警示：不要覆盖整条 Path", "Warning about overwriting Path",
      "看到只有一行、里面已有很多目录时，先点“取消”，不要清空后粘贴。不要用 setx PATH 重写整条列表，长值可能被截断。删错目录会让其他命令失效，乱调顺序可能启动错误版本。系统变量还会影响其他用户和服务。遇到权限提示且不清楚用途就取消。",
      "If you see one long existing value, cancel instead of replacing it. Avoid setx PATH because it can truncate long values. Deleting folders can break commands and reordering can select a different program. System changes can affect other users and services. Cancel unexpected permission prompts."],
    ["9. 在新窗口验证", "9. Verify in a new window",
      "彻底退出旧终端和编辑器，重新打开 cmd。第一行应显示你复制的目录，第二行应能找到 javac.exe，接下来两行列出命令位置，最后两行显示版本。再打开项目试一次，重启 NS 查看卡片。",
      "Exit old terminals and editors, then open a fresh cmd. Expect your folder, a listing for javac.exe, command paths and finally version numbers. Try your project and restart NS to refresh the cards.",
      ["echo %JAVA_HOME%", "dir \"%JAVA_HOME%\\bin\\javac.exe\"", "where.exe java", "where.exe javac", "java -version", "javac -version"]],
    ["10. 常见问题怎么查", "10. Troubleshoot",
      "原样显示 %JAVA_HOME% 时，检查变量名是否拼错、是否保存、是否新开了窗口。找不到 javac.exe 时，检查目录末尾有没有多写一层 bin。列出多个路径时先核对第一条，旧版 Java 可能更靠前。只有编辑器报错时，还要检查项目自己的 JDK 设置。",
      "If %JAVA_HOME% prints literally, check spelling, saving and whether the shell is new. If javac.exe is missing, check for an extra bin. With several results, check the first path for an older Java. If only the editor fails, check its project JDK."],
    ["11. 改错了怎么恢复", "11. Restore the previous settings",
      "未保存时点“取消”。已经保存就重新点“配置”，在刚改过的区域把 JAVA_HOME 恢复为原值，原来没有才删除这次新建的变量。在 Path 的编辑列表中只删本次新增的那一行，按备份恢复原顺序。不要删除整个 Path。逐层确定后重新打开终端验证。",
      "Cancel unsaved changes. Otherwise reopen Configure and restore the old JAVA_HOME in the same scope. Remove it only if newly created. Remove only the Path row you added and restore the previous order. Never delete the whole Path. Confirm, reopen the terminal and retest."],
    ["按需查阅以下 14 项", "Reference for the 14 variables",
      "只查你正在用的工具。先看这项该不该手动填。需要时按第 7 步操作，把变量名和目录换成对应工具的值。下方命令可复制到新开的 cmd 逐行核对。若 echo 原样输出带百分号的名字，表示该窗口没有读到值。",
      "Look up just the tool you need. An existing directory does not guarantee a matching version. Run the example checks one line at a time in cmd."]
  ];

  const variableGuide = [
    ["JAVA_HOME", "指向 JDK 根目录。填成 JRE 或 bin 可能导致 Maven、Gradle 找不到编译器。", "Use the JDK root. A JRE or bin path can prevent Maven or Gradle from finding the compiler.", "where.exe javac"],
    ["PYTHONPATH", "只在项目要求额外导入目录时填写，多个目录用分号分隔。它不能解决 python 命令找不到的问题。全局设置可能让不同项目导入错误版本，优先使用虚拟环境。", "Extra import directories are separated by semicolons. Global overrides can load the wrong module version. Prefer a virtual environment.", "python -c \"import sys; print(sys.path)\""],
    ["CONDA_PREFIX", "由 conda activate 自动设置。手动固定会让脚本读到错误的活动环境，建议用 conda info --envs 核对。", "Let conda activate set this. Pinning it can mislead scripts about the active environment. Check conda info --envs.", "conda info --envs"],
    ["GOPATH", "打开 cmd，输入 go env GOPATH，已显示可用目录就保留默认值。改动会改变默认工具安装和模块缓存位置，旧命令可能找不到。", "Check go env GOPATH. Moving the workspace can change the default binary and module cache paths, hiding installed tools.", "go env GOPATH"],
    ["GOROOT", "通常由 Go 自动定位。用 go env GOROOT 查看，指向旧版本可能导致标准库和编译器不匹配。", "Usually detected by Go. Check go env GOROOT. A stale root can mismatch the compiler and standard library.", "go env GOROOT"],
    ["CARGO_HOME", "默认位置通常是 %USERPROFILE%\\.cargo。保存 Cargo 配置、缓存和工具。改目录前备份配置并核对 Path 中的 bin，否则 cargo install 安装的命令可能失效。", "Stores Cargo configuration, caches and tools. Back up settings and check the bin entry in Path or installed commands may disappear.", "where.exe cargo"],
    ["RUSTUP_HOME", "保存 Rust 工具链，通常是 %USERPROFILE%\\.rustup，和 Cargo 的目录分开。改到空目录会让已装版本不可见，先用 rustup show 记录当前配置。", "Stores Rust toolchains. An empty destination hides installed versions. Record rustup show before moving.", "rustup show"],
    ["DOTNET_ROOT", "仅在自定义运行时目录等场景设置。指向对应架构的 .NET 根目录，填错可能导致应用找不到运行时。用 dotnet --info 核对。", "For a custom runtime, use the .NET root for the app architecture. A wrong path may prevent startup. Check dotnet --info.", "dotnet --info"],
    ["NVM_HOME", "在 cmd 中输入 where.exe nvm，核对 nvm.exe 所在目录。一般由 nvm-windows 安装器设置。移错位置会导致 nvm 或已安装的 Node.js 版本不可用。", "Use the nvm-windows installer folder containing nvm.exe. Moving it can hide nvm or installed Node.js versions.", "where.exe nvm"],
    ["NVM_SYMLINK", "由 nvm-windows 管理，不能占用已有的实体目录。冲突时 nvm use 可能失败，先用 where.exe node 核对，勿直接删除旧目录。", "Let nvm-windows manage the link. An existing physical folder can block nvm use. Check where.exe node before touching old folders.", "where.exe node"],
    ["ANDROID_HOME", "打开 Android Studio，依次点 Tools → SDK Manager，复制 Android SDK Location 显示的目录。填成 platform-tools 可能导致 Gradle 找不到 SDK。下面命令只检查已安装的平台工具目录。", "Use the SDK root shown in Android Studio’s SDK Manager. Selecting platform-tools can prevent Gradle from locating the SDK.", "dir \"%ANDROID_HOME%\\platform-tools\""],
    ["VCPKG_ROOT", "找到 vcpkg.exe 所在的安装目录，确认里面有 scripts\\buildsystems\\vcpkg.cmake。指错可能导致 CMake 找不到依赖。", "Use the vcpkg root containing scripts\\buildsystems\\vcpkg.cmake. A wrong root can break dependency lookup in CMake.", "dir \"%VCPKG_ROOT%\\scripts\\buildsystems\\vcpkg.cmake\""],
    ["OLLAMA_MODELS", "先在新盘建一个自己能读写、空间充足的文件夹，值填文件夹路径。改值不会搬走旧模型，重启 Ollama 后用 ollama list 核对，避免重复下载。", "Choose a writable model folder with sufficient space. Changing this does not move models. Restart Ollama and check ollama list before downloading again.", "ollama list"],
    ["HF_HOME", "若要更换 Hugging Face 的存储位置，选只有自己能访问的文件夹。这里会保存缓存和登录令牌。改目录可能需要重新登录和下载。不要选共享文件夹，其他用户可能读到你的令牌。", "Hugging Face stores caches and tokens here. Moving may require another login or download. Use a private directory to protect tokens."]
  ];

  function openEnvironmentGuide() {
    const dialog = document.getElementById("env-guide-dialog");
    const body = dialog.querySelector(".modal-body");
    const en = state.lang === "en";
    dialog.querySelector("button").setAttribute("aria-label", en ? "Close" : "关闭");
    const warning = document.createElement("strong");
    warning.id = "env-guide-warning";
    warning.textContent = en ? "Unset variables usually don’t affect normal use" : "未配置通常不影响使用";
    body.replaceChildren(warning);
    function appendSection(label, text, commands = []) {
      const section = document.createElement("section");
      const title = document.createElement("h3");
      title.className = "disclosure-title";
      title.textContent = label;
      const paragraph = document.createElement("p");
      paragraph.className = "about-p";
      paragraph.textContent = text;
      section.append(title, paragraph);
      for (const command of commands) {
        const line = document.createElement("code");
        line.textContent = command;
        section.appendChild(line);
      }
      body.appendChild(section);
    }
    for (const [zh, english, advice, translation, commands] of guideSteps) {
      appendSection(en ? english : zh, en ? translation : advice, commands);
    }
    for (const [name, zh, english, check] of variableGuide) {
      appendSection(name, en ? english : zh, [check || "echo %" + name + "%"]);
    }
    dialog.showModal();
    body.scrollTop = 0;
  }

  function initEvents() {
    for (const btn of document.querySelectorAll(".nav-item[data-nav]")) {
      btn.addEventListener("click", () => switchView(btn.dataset.nav));
    }

    document.getElementById("btn-jump-health").addEventListener("click", () => {
      state.pathFilter = "issues";
      syncPathFilterChips();
      if (state.report) renderPathTable(state.report.pathEntries || []);
      switchView("health");
    });

    document.getElementById("env-guide").addEventListener("click", openEnvironmentGuide);
    document.getElementById("env-configure").addEventListener("click", () => {
      sendHost({ cmd: "openEnvironmentSettings" });
    });

    const smaller = document.getElementById("env-smaller");
    const reset = document.getElementById("env-reset");
    const larger = document.getElementById("env-larger");
    let zoom = 100;
    function setZoom(value) {
      zoom = Math.max(80, Math.min(160, value));
      document.getElementById("env-vars-container").style.setProperty("--env-zoom", zoom / 100);
      reset.textContent = zoom + "%";
      smaller.disabled = zoom === 80;
      larger.disabled = zoom === 160;
    }
    smaller.addEventListener("click", () => setZoom(zoom - 10));
    larger.addEventListener("click", () => setZoom(zoom + 10));
    reset.addEventListener("click", () => setZoom(100));

    document.getElementById("btn-theme-toggle").addEventListener("click", toggleTheme);

    document.getElementById("btn-lang-toggle").addEventListener("click", () => {
      state.lang = state.lang === "zh" ? "en" : "zh";
      sendHost({ cmd: "lang", lang: state.lang });
      applyI18n();
    });

    document.getElementById("btn-scan").addEventListener("click", () => sendHost({ cmd: "scan" }));
    document.getElementById("btn-rescan-health").addEventListener("click", () => sendHost({ cmd: "scan" }));

    const envInput = document.getElementById("env-search-input");
    const envClear = document.getElementById("env-search-clear");
    envInput.addEventListener("input", () => {
      state.envQuery = envInput.value;
      envClear.hidden = state.envQuery.length === 0;
      if (state.report) renderEnvironmentTable(state.report);
    });
    envClear.addEventListener("click", () => {
      envInput.value = "";
      state.envQuery = "";
      envClear.hidden = true;
      if (state.report) renderEnvironmentTable(state.report);
      envInput.focus();
    });
    document.getElementById("btn-reset-env-filter").addEventListener("click", () => {
      state.envCat = "ALL";
      envInput.value = "";
      state.envQuery = "";
      envClear.hidden = true;
      if (state.report) {
        renderCategoryPills(state.report);
        renderEnvironmentTable(state.report);
      }
    });

    document.getElementById("path-search-input").addEventListener("input", (e) => {
      state.pathQuery = e.target.value;
      if (state.report) renderPathTable(state.report.pathEntries || []);
    });

    document.getElementById("catalog-search-input").addEventListener("input", (e) => {
      state.catalogQuery = e.target.value;
      if (state.report) renderCatalogView(state.report);
    });

    syncPathFilterChips();
    for (const chip of document.querySelectorAll("#path-filter-group .chip")) {
      chip.addEventListener("click", () => {
        state.pathFilter = chip.dataset.pathFilter;
        syncPathFilterChips();
        if (state.report) renderPathTable(state.report.pathEntries || []);
      });
    }

    // 导出菜单精确定位
    const expPopover = document.getElementById("export-popover");
    expPopover.addEventListener("beforetoggle", (ev) => {
      if (ev.newState === "open") positionExportPopover();
    });
    window.addEventListener("resize", () => {
      if (expPopover.matches(":popover-open")) positionExportPopover();
    });

    for (const btn of expPopover.querySelectorAll("[data-export]")) {
      btn.addEventListener("click", () => {
        if (typeof expPopover.hidePopover === "function") expPopover.hidePopover();
        if (!state.report) return;
        const action = btn.dataset.export;
        if (action === "copy-md") {
          sendHost({ cmd: "copy", text: buildMarkdownReport(), label: "Markdown" });
        } else if (action === "save-md") {
          sendHost({ cmd: "export", format: "md", content: buildMarkdownReport() });
        } else if (action === "save-json") {
          sendHost({ cmd: "export", format: "json", content: JSON.stringify(state.report, null, 2) });
        } else if (action === "save-txt") {
          sendHost({ cmd: "export", format: "txt", content: buildTextReport() });
        }
      });
    }

    // 可排序表格事件：兼容 Invoker command 与特征检测回退，保证单次点击精准切换升/降序
    const envTable = document.getElementById("env-table");
    envTable.addEventListener("command", (ev) => {
      if (ev.command === "--sort") sortByHeaderButton(ev.source);
    });
    if (!("commandForElement" in HTMLButtonElement.prototype)) {
      for (const button of envTable.tHead.querySelectorAll('button[command="--sort"]')) {
        button.addEventListener("click", () => sortByHeaderButton(button));
      }
    }

    const detailDlg = document.getElementById("detail-dialog");
    document.getElementById("btn-detail-open-path").addEventListener("click", () => openInstallFolder(state.activeItem));
    document.getElementById("btn-detail-website").addEventListener("click", () => {
      if (state.activeItem && state.activeItem.url) {
        sendHost({ cmd: "openUrl", url: state.activeItem.url });
      }
    });
    document.getElementById("btn-detail-open-dir").addEventListener("click", () => {
      if (state.activeItem && state.activeItem.exePath) {
        sendHost({ cmd: "openDir", path: state.activeItem.path, exePath: state.activeItem.exePath });
      }
    });
    document.getElementById("btn-detail-uninstall").addEventListener("click", () => {
      const target = state.activeItem;
      detailDlg.close();
      promptUninstall(target);
    });

    const unDlg = document.getElementById("uninstall-dialog");
    unDlg.addEventListener("close", () => {
      const choice = unDlg.returnValue;
      unDlg.returnValue = "";
      if (choice === "confirm" && state.pendingUninstallItem) {
        sendHost({
          cmd: "uninstall",
          id: state.pendingUninstallItem.id,
          name: state.pendingUninstallItem.name
        });
      }
      state.pendingUninstallItem = null;
    });

    if (!("closedBy" in HTMLDialogElement.prototype)) {
      const outside = (e, dialog) => {
        const r = dialog.getBoundingClientRect();
        return e.clientX < r.left || e.clientX > r.right || e.clientY < r.top || e.clientY > r.bottom;
      };
      for (const dialog of document.querySelectorAll('dialog[closedby="any"]')) {
        let pressedOutside = false;
        dialog.addEventListener("pointerdown", (e) => { pressedOutside = outside(e, dialog); });
        dialog.addEventListener("pointerup", (e) => { if (pressedOutside && outside(e, dialog)) dialog.close(); });
      }
    }

    window.addEventListener("keydown", (e) => {
      if (e.key === "F5") {
        e.preventDefault();
        sendHost({ cmd: "scan" });
      } else if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "f") {
        e.preventDefault();
        let targetInput = envInput;
        if (state.activeView === "health") targetInput = document.getElementById("path-search-input");
        else if (state.activeView === "catalog") targetInput = document.getElementById("catalog-search-input");
        else if (state.activeView === "about") {
          switchView("overview");
          targetInput = envInput;
        }
        targetInput.focus();
        targetInput.select();
      }
    });
  }

  function syncPathFilterChips() {
    for (const chip of document.querySelectorAll("#path-filter-group .chip")) {
      const selected = chip.dataset.pathFilter === state.pathFilter;
      chip.classList.toggle("is-selected", selected);
      chip.setAttribute("aria-pressed", String(selected));
    }
  }

  window.__nsPreview = {
    switchView,
    setTheme(scheme) {
      document.querySelector('meta[name="color-scheme"]').content = scheme;
      syncResolvedThemeAttr();
    },
    openFirstDetail() {
      if (state.report && state.report.items.length > 0) {
        openDetailDialog(state.report.items[0]);
      }
    },
    closeDialogs() {
      for (const d of document.querySelectorAll("dialog[open]")) d.close();
    }
  };

  syncResolvedThemeAttr();
  applyI18n();
  initEvents();
  if (desktop) desktop.addEventListener("message", (event) => handleHostMessage(event.data));
  else connectEventStream();
  sendHost({ cmd: "scan" });
})();
