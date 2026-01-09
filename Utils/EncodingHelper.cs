using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace BDEReadWinForms.Utils
{
    public static class EncodingHelper
    {
        private static readonly Regex CTRL_CHARS_RE = new Regex("[\\x00-\\x08\\x0B\\x0C\\x0E-\\x1F]", RegexOptions.Compiled);
        private static readonly Regex NUL_PREFIX_RE = new Regex("^(?:NUL[\\s\\x00]*)+", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex DATE_HEAD_RE = new Regex("^\\s*\\d{2}\\.\\d{2}\\.\\d{4};", RegexOptions.Compiled);

        public static string GuessAndDecode(byte[] raw)
        {
            // UTF-8 BOM
            if (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF)
                return Encoding.UTF8.GetString(raw, 3, raw.Length - 3);

            // UTF-16 LE/BE BOM
            if (raw.Length >= 2 && raw[0] == 0xFF && raw[1] == 0xFE) // LE
                return Encoding.Unicode.GetString(raw, 2, raw.Length - 2);
            if (raw.Length >= 2 && raw[0] == 0xFE && raw[1] == 0xFF) // BE
                return Encoding.BigEndianUnicode.GetString(raw, 2, raw.Length - 2);

            // lots of nulls -> probably UTF-16 LE
            int nulls = 0;
            foreach (var b in raw) if (b == 0) nulls++;
            if (nulls > Math.Max(8, raw.Length / 16))
            {
                try { return Encoding.Unicode.GetString(raw); } catch { return Encoding.BigEndianUnicode.GetString(raw); }
            }

            // try strict UTF-8
            try
            {
                return Encoding.UTF8.GetString(raw);
            }
            catch
            {
                // fallback to Windows-1254 (cp1254)
                try { return Encoding.GetEncoding(1254).GetString(raw); }
                catch { return Encoding.Default.GetString(raw); }
            }
        }

        public static string CleanLine(string line)
        {
            if (line == null) return "";
            string s = line.TrimStart();
            s = NUL_PREFIX_RE.Replace(s, "");
            s = s.Replace("\0", "");
            s = CTRL_CHARS_RE.Replace(s, "");
            s = s.TrimStart();
            return s;
        }

        public static bool LooksLikeDateHead(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            return DATE_HEAD_RE.IsMatch(s);
        }
    }
}
