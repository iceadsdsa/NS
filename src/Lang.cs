using System;
using System.Globalization;

namespace NS
{
    internal static class L
    {
        public static bool En = Detect();

        static bool Detect()
        {
            try
            {
                string ui = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                if (ui.Equals("zh", StringComparison.OrdinalIgnoreCase)) return false;
                string inst = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
                if (inst.Equals("zh", StringComparison.OrdinalIgnoreCase)) return false;
                return true;
            }
            catch { return false; }
        }

        public static string T(string zh, string en) { return En ? en : zh; }

        public static string Cat(string language)
        {
            if (!En || string.IsNullOrEmpty(language)) return language ?? "";
            switch (language)
            {
                case "开发工具": return "Dev Tools";
                case "AI 与 IDE": return "AI & IDEs";
                case "数据库": return "Databases";
                case "其他": return "Other";
                default: return language;
            }
        }
    }
}
