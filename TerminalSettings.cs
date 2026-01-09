using System;

namespace BDEReadWinForms
{
    public class TerminalSettings
    {
        public string LogFolderPath { get; set; }
        public string ReportOutputFolder { get; set; }
        public string ReportInterval { get; set; } // "Günlük", "Haftalýk", "Aylýk"
        public bool AutoCloseOnSuccess { get; set; } // Ýþlem bitince pencereyi otomatik kapat
        public bool EnableLogging { get; set; } // Terminal çalýþtýrmasýný logla

        public TerminalSettings()
        {
            LogFolderPath = "";
            ReportOutputFolder = "";
            ReportInterval = "Haftalýk";
            AutoCloseOnSuccess = true;
            EnableLogging = false;
        }

        public static TerminalSettings Load()
        {
            string settingsPath = GetSettingsPath();
            if (!System.IO.File.Exists(settingsPath))
                return new TerminalSettings();

            try
            {
                string json = System.IO.File.ReadAllText(settingsPath);
                return JsonHelper.Deserialize<TerminalSettings>(json);
            }
            catch
            {
                return new TerminalSettings();
            }
        }

        public void Save()
        {
            string settingsPath = GetSettingsPath();
            string json = JsonHelper.Serialize(this);
            System.IO.File.WriteAllText(settingsPath, json);
        }

        private static string GetSettingsPath()
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            return System.IO.Path.Combine(appFolder, "TermSettings.json");
        }
    }

    public static class JsonHelper
    {
        public static string Serialize(object obj)
        {
            // Manuel JSON serialization - Newtonsoft kullanmýyoruz çünkü .NET 4.0
            if (obj is TerminalSettings ts)
            {
                return $@"{{
  ""LogFolderPath"": ""{EscapeJson(ts.LogFolderPath)}"",
  ""ReportOutputFolder"": ""{EscapeJson(ts.ReportOutputFolder)}"",
  ""ReportInterval"": ""{EscapeJson(ts.ReportInterval)}"",
  ""AutoCloseOnSuccess"": {(ts.AutoCloseOnSuccess ? "true" : "false")},
  ""EnableLogging"": {(ts.EnableLogging ? "true" : "false")}
}}";
            }
            return "{}";
        }

        public static T Deserialize<T>(string json) where T : class, new()
        {
            var obj = new T();
            if (obj is TerminalSettings ts)
            {
                ts.LogFolderPath = ExtractJsonValue(json, "LogFolderPath");
                ts.ReportOutputFolder = ExtractJsonValue(json, "ReportOutputFolder");
                ts.ReportInterval = ExtractJsonValue(json, "ReportInterval");
                ts.AutoCloseOnSuccess = ExtractJsonBoolValue(json, "AutoCloseOnSuccess", true);
                ts.EnableLogging = ExtractJsonBoolValue(json, "EnableLogging", false);
            }
            return obj;
        }

        private static string ExtractJsonValue(string json, string key)
        {
            string pattern = $"\"{key}\"\\s*:\\s*\"([^\"]*)\"";
            var match = System.Text.RegularExpressions.Regex.Match(json, pattern);
            return match.Success ? UnescapeJson(match.Groups[1].Value) : "";
        }

        private static bool ExtractJsonBoolValue(string json, string key, bool defaultValue)
        {
            string pattern = $"\"{key}\"\\s*:\\s*(true|false)";
            var match = System.Text.RegularExpressions.Regex.Match(json, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value.Equals("true", StringComparison.InvariantCultureIgnoreCase);
            }
            return defaultValue;
        }

        private static string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }

        private static string UnescapeJson(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Replace("\\n", "\n").Replace("\\r", "\r").Replace("\\\"", "\"").Replace("\\\\", "\\");
        }
    }
}
