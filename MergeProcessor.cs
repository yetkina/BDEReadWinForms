using BDEReadWinForms.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace BDEReadWinForms
{
    public class MergeProcessor
    {
        public Action<string> Log;
        public Action<int> Progress;

        private static readonly Regex DATE_HEAD_RE = new Regex("^\\s*\\d{2}\\.\\d{2}\\.\\d{4};", RegexOptions.Compiled);

        public void Merge(string[] inputFiles, string outPath, DateTime? startDt, DateTime? endDt, bool dedup)
        {
            Log?.Invoke("Toplam dosya: " + inputFiles.Length);
            var kept = new List<Tuple<DateTime, string>>();
            HashSet<string> seen = dedup ? new HashSet<string>() : null;

            int totalFiles = inputFiles.Length;
            for (int fi = 0; fi < totalFiles; fi++)
            {
                var fp = inputFiles[fi];
                Log?.Invoke($"[{fi+1}/{totalFiles}] {fp}");
                byte[] raw = File.ReadAllBytes(fp);
                string text = EncodingHelper.GuessAndDecode(raw);
                var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);

                foreach (var rawLine in lines)
                {
                    string s = EncodingHelper.CleanLine(rawLine);
                    if (string.IsNullOrEmpty(s) || !DATE_HEAD_RE.IsMatch(s)) continue;
                    DateTime? ts = ParseDtFromLine(s);
                    if (ts == null) continue;
                    if (startDt.HasValue && ts.Value < startDt.Value) continue;
                    if (endDt.HasValue && ts.Value > endDt.Value) continue;
                    if (seen != null) { if (seen.Contains(s)) continue; seen.Add(s); }
                    kept.Add(Tuple.Create(ts.Value, s));
                }

                Progress?.Invoke((int)(100.0 * (fi + 1) / totalFiles));
            }

            if (!kept.Any())
            {
                Log?.Invoke("Uyarı: Filtre sonrası satır bulunamadı.");
                return;
            }

            kept.Sort((a,b)=> a.Item1.CompareTo(b.Item1));
            try
            {
                Log?.Invoke($"Tarih aralığı: {kept.First().Item1} → {kept.Last().Item1}");
            }
            catch { }

            Directory.CreateDirectory(Path.GetDirectoryName(outPath) ?? ".");
            using (var fw = new StreamWriter(outPath, false, Encoding.UTF8))
            {
                foreach (var t in kept) fw.WriteLine(t.Item2);
            }

            Progress?.Invoke(100);
            Log?.Invoke("Bitti ✔");
            Log?.Invoke($"  Okunan satır: {kept.Count}");
            Log?.Invoke($"  Çıktı: {outPath}");
        }

        private DateTime? ParseDtFromLine(string line)
        {
            // Assume format: "dd.MM.yyyy;HH:MM:SS;..."
            try
            {
                var parts = line.Split(';');
                if (parts.Length < 2) return null;
                string d = parts[0].Trim();
                string t = parts[1].Trim();
                DateTime dt = DateTime.ParseExact(d + " " + t, "dd.MM.yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                return dt;
            }
            catch { return null; }
        }
    }
}
