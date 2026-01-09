using BDEReadWinForms.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using ClosedXML.Excel;

namespace BDEReadWinForms
{
    public class BdeProcessor
    {
        public Action<string> Info;
        public Action<int> Progress;
        public Action<string> Step;
        public Action<string> Timing;

        private const string CSV_SEPARATOR = ",";
        private const int BATCH_SIZE = 50000;

        // Regex cache - derlemeli regex'ler
        private static readonly System.Text.RegularExpressions.Regex ParccaAdiLzrRegex = 
            new System.Text.RegularExpressions.Regex(@"^\(PARTCODE=(.*)\)\s*$", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);
        
        private static readonly System.Text.RegularExpressions.Regex IfsValidationRegex = 
            new System.Text.RegularExpressions.Regex("^(?:TY|T)[0-9]", System.Text.RegularExpressions.RegexOptions.Compiled);
        
        private static readonly System.Text.RegularExpressions.Regex IfsExcludeRegex = 
            new System.Text.RegularExpressions.Regex("^(?:(?:TY|T)[0-9]|TR-)", System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);


        public void ProcessPipeline(string logPath, string outXlsxPath, DateTime? filterStartDate = null, DateTime? filterEndDate = null)
        {
            var t0 = DateTime.Now;
            var timings = new Dictionary<string, double>();

            string tmpRoot = Path.Combine(Path.GetTempPath(), "bde_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmpRoot);
            string tmpCsv = Path.Combine(tmpRoot, "bdefile.csv");
            string midCsv = Path.Combine(tmpRoot, "BdeCsv.csv");

            try
            {
                if (Progress != null) Progress(2);
                if (Step != null) Step("Baþlatýlýyor...");
                string filterInfo = (filterStartDate.HasValue && filterEndDate.HasValue) 
                    ? $" (Tarih: {filterStartDate:dd.MM.yyyy} - {filterEndDate:dd.MM.yyyy})"
                    : "";
                if (Info != null) Info($"BDE .log ? CSV ? XLSX dönüþümü baþlýyor...{filterInfo}");

                var s1 = DateTime.Now;
                if (Info != null) Info($".log ? .csv: {Path.GetFileName(logPath)} ? {Path.GetFileName(tmpCsv)}");
                BdeLogToCsv(logPath, tmpCsv);
                timings["A1 .log?.csv"] = (DateTime.Now - s1).TotalSeconds;
                if (Progress != null) Progress(40);

                var s2 = DateTime.Now;
                if (Info != null) Info($"CSV ? iþlenmiþ CSV: {Path.GetFileName(tmpCsv)} ? {Path.GetFileName(midCsv)}");
                CsvProcessingLogic(tmpCsv, midCsv, filterStartDate, filterEndDate);
                timings["A2 .csv?iþlenmiþ .csv"] = (DateTime.Now - s2).TotalSeconds;
                if (Progress != null) Progress(80);

                var s3 = DateTime.Now;
                if (Info != null) Info($"CSV ? final XLSX: {Path.GetFileName(midCsv)} ? {Path.GetFileName(outXlsxPath)}");
                CsvToXlsxWithRules(midCsv, outXlsxPath);
                timings["A3 .csv?final .xlsx"] = (DateTime.Now - s3).TotalSeconds;
                if (Progress != null) Progress(100);
            }
            finally
            {
                foreach (var kv in timings) 
                {
                    if (Timing != null) Timing($"{kv.Key}: {kv.Value:F2} sn");
                }
                try { Directory.Delete(tmpRoot, true); } catch { }
                var total = (DateTime.Now - t0).TotalSeconds;
                if (Info != null) Info($"Toplam: {total:F2} sn");
            }
        }

        private void BdeLogToCsv(string logPath, string outCsv)
        {
            Step?.Invoke(".log okunuyor");
            using (var sr = new StreamReader(logPath, Encoding.UTF8, true))
            using (var sw = new StreamWriter(outCsv, false, Encoding.UTF8))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    var s = EncodingHelper.CleanLine(line);
                    if (string.IsNullOrEmpty(s)) continue;
                    sw.WriteLine(s.Replace(";", CSV_SEPARATOR));
                }
            }
        }

        private void CsvProcessingLogic(string csvPath, string outCsv, DateTime? filterStartDate = null, DateTime? filterEndDate = null)
        {
            Step?.Invoke("CSV iþleniyor");
            using (var sr = new StreamReader(csvPath, Encoding.UTF8))
            using (var sw = new StreamWriter(outCsv, false, Encoding.UTF8))
            {
                sw.WriteLine("Tarih, Saat, Ncp_Dosya_Adi, Parca_Adi_Lzr, Parca_Adi_IFS, Parca_Sayisi, Cut_Time, Plaka_Olcusu");
                
                string ncp_dosya_adi = "";
                string plaka_olcusu = "";
                string line;
                int lineNum = 0;
                int dataWritten = 0;
                var sb = new StringBuilder(1024);
                var colSeparator = new[] { ',' };
                
                while ((line = sr.ReadLine()) != null)
                {
                    lineNum++;
                    var cols = line.Split(colSeparator, StringSplitOptions.None);
                    if (cols.Length < 10) continue;

                    int v9i = 0;
                    try { v9i = Convert.ToInt32(cols[9]); } catch { v9i = 0; }

                    if (v9i == 10)
                    {
                        ncp_dosya_adi = cols.Length > 10 ? cols[10] : "";
                        var p17 = cols.Length > 16 ? cols[16] : "";
                        var p18 = cols.Length > 17 ? cols[17] : "";
                        var p19 = cols.Length > 18 ? cols[18] : "";
                        plaka_olcusu = string.Join("x", new[] { p19, p18, p17 }.Where(s => !string.IsNullOrEmpty(s)));
                    }

                    if (v9i > 0 && v9i < 10)
                    {
                        string raw = cols.Length > 10 ? (cols[10] ?? "") : "";
                        string parca_adi_lzr = ExtractParcaAdiLzr(raw);
                        string tarih = cols.Length > 0 ? cols[0] : "";
                        string saat = cols.Length > 1 ? cols[1] : "";
                        string cut_time = cols.Length > 8 ? cols[8] : "";
                        string parca_sayisi = cols.Length > 9 ? cols[9] : "";

                        // Tarih filtreleme
                        if (filterStartDate.HasValue && filterEndDate.HasValue)
                        {
                            if (!TryParseDateFromString(tarih, out DateTime rowDate))
                                continue;
                            if (rowDate.Date < filterStartDate.Value.Date || rowDate.Date > filterEndDate.Value.Date)
                                continue;
                        }

                        string parca_adi_ifs = string.IsNullOrEmpty(parca_adi_lzr) ? "PARCA_ADI_YOK" : IfsFromLzr(parca_adi_lzr);
                        if (string.IsNullOrEmpty(parca_adi_lzr)) parca_adi_lzr = "PARCA_ADI_KAYITLI_DEGIL";

                        sb.Clear();
                        sb.Append(EscapeCsv(tarih)).Append(",");
                        sb.Append(EscapeCsv(saat)).Append(",");
                        sb.Append(EscapeCsv(ncp_dosya_adi)).Append(",");
                        sb.Append(EscapeCsv(parca_adi_lzr)).Append(",");
                        sb.Append(EscapeCsv(parca_adi_ifs)).Append(",");
                        sb.Append(EscapeCsv(parca_sayisi)).Append(",");
                        sb.Append(EscapeCsv(cut_time)).Append(",");
                        sb.Append(EscapeCsv(plaka_olcusu));
                        sw.WriteLine(sb.ToString());
                        dataWritten++;
                    }

                    if (lineNum % BATCH_SIZE == 0)
                    {
                        GC.Collect(0, GCCollectionMode.Optimized);
                    }
                }
                
                Info?.Invoke($"CSV: {lineNum} satir okundu, {dataWritten} satir yazildi");
            }
        }

        private void CsvToXlsxWithRules(string csvPath, string outXlsx)
        {
            Step?.Invoke("CSV ? final XLSX yazýlýyor");
            
            const int ROWS_PER_SHEET = 50000;
            string[] headerLine = null;
            
            using (var wb = new XLWorkbook())
            {
                int sheetNum = 1;
                var ws = wb.Worksheets.Add($"Sheet{sheetNum}");
                int r = 1;
                int totalRows = 0;
                int lineNum = 0;

                using (var sr = new StreamReader(csvPath, Encoding.UTF8))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        lineNum++;
                        var cols = line.Split(new[] { ',' }, StringSplitOptions.None);
                        
                        if (lineNum == 1)
                        {
                            headerLine = cols;
                            ws.Cell(r, 1).Value = "Hafta";
                            for (int c = 0; c < cols.Length; c++)
                            {
                                ws.Cell(r, c + 2).Value = cols[c];
                            }
                            r++;
                            continue;
                        }

                        if (r > ROWS_PER_SHEET)
                        {
                            ApplyFormatting(ws);
                            
                            sheetNum++;
                            ws = wb.Worksheets.Add($"Sheet{sheetNum}");
                            r = 1;
                            
                            ws.Cell(r, 1).Value = "Hafta";
                            for (int c = 0; c < headerLine.Length; c++)
                            {
                                ws.Cell(r, c + 2).Value = headerLine[c];
                            }
                            r++;
                        }

                        int hafta = WeekFromDateStr(cols.Length > 0 ? cols[0] : "");
                        ws.Cell(r, 1).Value = hafta;

                        for (int c = 0; c < cols.Length; c++)
                        {
                            ws.Cell(r, c + 2).Value = cols[c];
                        }

                        if (cols.Length > 4)
                        {
                            string v = cols[4];
                            if (!IfsExcludeRegex.IsMatch(v ?? ""))
                            {
                                string renk = "2F75B5";
                                if (v != null && (v.StartsWith("ResidualSheetCuts") || v.StartsWith("SkeletonCut"))) renk = "FF9999";
                                else if (v != null && v.StartsWith("CommonCutPart")) renk = "C6E0B4";
                                else if (v != null && v.StartsWith("PARCA_ADI_YOK")) renk = "FF0000";
                                
                                ws.Cell(r, 6).Style.Fill.BackgroundColor = XLColor.FromHtml("#" + renk);
                            }
                        }

                        r++;
                        totalRows++;

                        if (lineNum % (BATCH_SIZE * 2) == 0)
                        {
                            GC.Collect(0, GCCollectionMode.Optimized);
                        }
                    }
                }

                foreach (var sheet in wb.Worksheets)
                {
                    ApplyFormatting(sheet);
                }

                Info?.Invoke($"XLSX: {totalRows} satir yazildi");
                wb.SaveAs(outXlsx);
            }
        }

        private void ApplyFormatting(IXLWorksheet sheet)
        {
            sheet.Column(1).Width = 8;
            sheet.Column(2).Width = 12;
            sheet.Column(3).Width = 10;
            sheet.Column(4).Width = 38;
            sheet.Column(5).Width = 60;
            sheet.Column(6).Width = 48;
            sheet.Column(7).Width = 12;
            sheet.Column(8).Width = 12;
            sheet.Column(9).Width = 18;

            // Tarih formatý (Sütun 2)
            sheet.Column(2).Style.NumberFormat.Format = "dd.mm.yyyy";
            
            // Saat formatý (Sütun 3) - HH:MM:SS
            sheet.Column(3).Style.NumberFormat.Format = "hh:mm:ss";
            
            // Metin formatý
            sheet.Column(4).Style.NumberFormat.Format = "@";
            sheet.Column(5).Style.NumberFormat.Format = "@";
            sheet.Column(6).Style.NumberFormat.Format = "@";

            var lastRow = sheet.LastRowUsed();
            if (lastRow != null)
            {
                for (int row = 2; row <= lastRow.RowNumber(); row++)
                {
                    sheet.Cell(row, 5).Style.Alignment.WrapText = true;
                    sheet.Cell(row, 6).Style.Alignment.WrapText = true;
                }
            }
        }

        #region helpers
        private string ExtractParcaAdiLzr(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            raw = raw.Trim();
            var m = ParccaAdiLzrRegex.Match(raw);
            if (m.Success) return m.Groups[1].Value.Trim();
            return raw;
        }

        private string IfsFromLzr(string lzr)
        {
            if (string.IsNullOrWhiteSpace(lzr)) return "PARCA_ADI_YOK";
            string s = lzr.Trim();
            if (s.ToUpper().StartsWith("TR-"))
            {
                int i = s.IndexOf(' ');
                return i == -1 ? s : s.Substring(0, i);
            }
            if (IfsValidationRegex.IsMatch(s))
            {
                int space = s.IndexOf(' ');
                int dash = s.IndexOf('-');
                var cuts = new List<int>();
                if (space != -1) cuts.Add(space);
                if (dash != -1) cuts.Add(dash);
                if (cuts.Any()) return s.Substring(0, cuts.Min());
                return s;
            }
            return s;
        }

        private string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.Contains(",") || s.Contains("\""))
            {
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            }
            return s;
        }

        private bool TryParseDateFromString(string dateStr, out DateTime result)
        {
            result = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(dateStr)) return false;
            
            string datePart = dateStr.Split(' ')[0];
            return DateTime.TryParseExact(datePart, new[] { "dd.MM.yyyy", "dd.MM.yy" }, 
                CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }

        private int WeekFromDateStr(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            if (TryParseDateFromString(s, out DateTime d))
            {
                var cal = CultureInfo.InvariantCulture.Calendar;
                return cal.GetWeekOfYear(d, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            }
            return 0;
        }
        #endregion

        public string SuggestNameFromFirstLastDates(string xlsxPath)
        {
            if (!File.Exists(xlsxPath)) return null;
            using (var wb = new XLWorkbook(xlsxPath))
            {
                var ws = wb.Worksheet(1);
                DateTime? first = null, last = null;
                
                for (int r = 2; r <= ws.LastRowUsed().RowNumber(); r++)
                {
                    var val = ws.Cell(r, 2).GetString();
                    if (!string.IsNullOrWhiteSpace(val) && first == null)
                    {
                        DateTime d;
                        if (DateTime.TryParse(val.Split(' ')[0], out d)) first = d;
                    }
                }
                
                for (int r = ws.LastRowUsed().RowNumber(); r >= 2; r--)
                {
                    var val = ws.Cell(r, 2).GetString();
                    if (!string.IsNullOrWhiteSpace(val))
                    {
                        DateTime d;
                        if (DateTime.TryParse(val.Split(' ')[0], out d)) { last = d; break; }
                    }
                }
                
                if (!first.HasValue || !last.HasValue) return null;
                if (first.Value.Year == last.Value.Year)
                    return string.Format("{0:dd.MM}-{1:dd.MM}.{2:yyyy}.xlsx", first.Value, last.Value, last.Value.Year);
                return string.Format("{0:dd.MM.yyyy}-{1:dd.MM.yyyy}.xlsx", first.Value, last.Value);
            }
        }

        public void ProcessPipelineAuto(string logFolderPath, string outputFolderPath, string reportInterval, Action<string> onInfo, Action<int> onProgress)
        {
            Info = onInfo;
            Progress = onProgress;
            Step = (s) => { };
            Timing = (s) => { };

            // Tarih aralýðýný hesapla
            DateRange dateRange = GetDateRangeForInterval(reportInterval);
            if (onInfo != null) onInfo($"?? Tarih aralýðý: {dateRange.StartDate:dd.MM.yyyy} - {dateRange.EndDate:dd.MM.yyyy}");

            // Log dosyalarýný bul (*bde* pattern)
            string[] logFiles = System.IO.Directory.GetFiles(logFolderPath, "*bde*", System.IO.SearchOption.TopDirectoryOnly);
            if (logFiles.Length == 0)
            {
                if (onInfo != null) onInfo("? *bde* adýnda log dosyasý bulunamadý!");
                return;
            }

            if (onInfo != null) onInfo($"? {logFiles.Length} log dosyasý bulundu");
            
            // Bulunan tüm log dosyalarýný listele
            foreach (var logFile in logFiles)
            {
                if (onInfo != null) onInfo($"  • {System.IO.Path.GetFileName(logFile)}");
            }

            // Excel dosya adý
            string timestamp = DateTime.Now.ToString("dd.MM.yy-HH.mm");
            string xlsxFileName = $"BDE_{timestamp}.xlsx";
            string xlsxPath = System.IO.Path.Combine(outputFolderPath, xlsxFileName);

            if (onInfo != null) onInfo($"?? Hedef: {xlsxPath}");
            if (onInfo != null) onInfo("");
            if (onInfo != null) onInfo("? Ýþlem baþlýyor...");

            try
            {
                ProcessPipelineFromMultipleLogs(logFiles, xlsxPath, dateRange.StartDate, dateRange.EndDate);
                if (onInfo != null) onInfo("");
                if (onInfo != null) onInfo($"? Excel dosyasý baþarýyla oluþturuldu!");
                if (onInfo != null) onInfo($"?? Dosya adý: {xlsxFileName}");
            }
            catch (Exception ex)
            {
                if (onInfo != null) onInfo("");
                if (onInfo != null) onInfo($"? Hata: {ex.Message}");
                throw;
            }
        }

        private void ProcessPipelineFromMultipleLogs(string[] logFilePaths, string outXlsxPath, DateTime filterStartDate, DateTime filterEndDate)
        {
            var t0 = DateTime.Now;
            var timings = new Dictionary<string, double>();

            string tmpRoot = Path.Combine(Path.GetTempPath(), "bde_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tmpRoot);
            string midCsv = Path.Combine(tmpRoot, "BdeCsv.csv");

            try
            {
                if (Progress != null) Progress(2);
                if (Step != null) Step("Baþlatýlýyor...");
                string filterInfo = $" (Tarih: {filterStartDate:dd.MM.yyyy} - {filterEndDate:dd.MM.yyyy})";
                if (Info != null) Info($"BDE .log ? CSV ? XLSX dönüþümü baþlýyor...{filterInfo}");

                var s1 = DateTime.Now;
                if (Info != null) Info($"Tüm log dosyalarý iþlenmiþ CSV'ye yazýlýyor...");
                BdeLogsToProcessedCsv(logFilePaths, midCsv, filterStartDate, filterEndDate);
                timings["A1 .log?iþlenmiþ .csv"] = (DateTime.Now - s1).TotalSeconds;
                if (Progress != null) Progress(80);

                var s2 = DateTime.Now;
                if (Info != null) Info($"CSV ? final XLSX: {Path.GetFileName(midCsv)} ? {Path.GetFileName(outXlsxPath)}");
                CsvToXlsxWithRules(midCsv, outXlsxPath);
                timings["A2 .csv?final .xlsx"] = (DateTime.Now - s2).TotalSeconds;
                if (Progress != null) Progress(100);
            }
            finally
            {
                foreach (var kv in timings)
                {
                    if (Timing != null) Timing($"{kv.Key}: {kv.Value:F2} sn");
                }
                try { Directory.Delete(tmpRoot, true); } catch { }
                var total = (DateTime.Now - t0).TotalSeconds;
                if (Info != null) Info($"Toplam: {total:F2} sn");
            }
        }

        private void BdeLogsToProcessedCsv(string[] logFilePaths, string outCsv, DateTime filterStartDate, DateTime filterEndDate)
        {
            Step?.Invoke("Log dosyalarý iþleniyor");
            
            using (var sw = new StreamWriter(outCsv, false, Encoding.UTF8))
            {
                sw.WriteLine("Tarih, Saat, Ncp_Dosya_Adi, Parca_Adi_Lzr, Parca_Adi_IFS, Parca_Sayisi, Cut_Time, Plaka_Olcusu");
                
                int totalLinesRead = 0;
                int totalDataWritten = 0;

                foreach (var logPath in logFilePaths)
                {
                    if (Info != null) Info($"Okunuyor: {Path.GetFileName(logPath)}");
                    
                    string ncp_dosya_adi = "";
                    string plaka_olcusu = "";
                    var sb = new StringBuilder(1024);
                    var colSeparator = new[] { ',' };
                    int lineNum = 0;
                    int dataWritten = 0;

                    using (var sr = new StreamReader(logPath, Encoding.UTF8, true))
                    {
                        string line;
                        while ((line = sr.ReadLine()) != null)
                        {
                            lineNum++;
                            var s = EncodingHelper.CleanLine(line);
                            if (string.IsNullOrEmpty(s)) continue;
                            
                            s = s.Replace(";", CSV_SEPARATOR);
                            var cols = s.Split(colSeparator, StringSplitOptions.None);
                            
                            if (cols.Length < 10) continue;

                            int v9i = 0;
                            try { v9i = Convert.ToInt32(cols[9]); } catch { v9i = 0; }

                            if (v9i == 10)
                            {
                                ncp_dosya_adi = cols.Length > 10 ? cols[10] : "";
                                var p17 = cols.Length > 16 ? cols[16] : "";
                                var p18 = cols.Length > 17 ? cols[17] : "";
                                var p19 = cols.Length > 18 ? cols[18] : "";
                                plaka_olcusu = string.Join("x", new[] { p19, p18, p17 }.Where(s2 => !string.IsNullOrEmpty(s2)));
                            }

                            if (v9i > 0 && v9i < 10)
                            {
                                string raw = cols.Length > 10 ? (cols[10] ?? "") : "";
                                string parca_adi_lzr = ExtractParcaAdiLzr(raw);
                                string tarih = cols.Length > 0 ? cols[0] : "";
                                string saat = cols.Length > 1 ? cols[1] : "";
                                string cut_time = cols.Length > 8 ? cols[8] : "";
                                string parca_sayisi = cols.Length > 9 ? cols[9] : "";

                                // Tarih filtreleme
                                if (!TryParseDateFromString(tarih, out DateTime rowDate))
                                    continue;
                                if (rowDate.Date < filterStartDate.Date || rowDate.Date > filterEndDate.Date)
                                    continue;

                                string parca_adi_ifs = string.IsNullOrEmpty(parca_adi_lzr) ? "PARCA_ADI_YOK" : IfsFromLzr(parca_adi_lzr);
                                if (string.IsNullOrEmpty(parca_adi_lzr)) parca_adi_lzr = "PARCA_ADI_KAYITLI_DEGIL";

                                sb.Clear();
                                sb.Append(EscapeCsv(tarih)).Append(",");
                                sb.Append(EscapeCsv(saat)).Append(",");
                                sb.Append(EscapeCsv(ncp_dosya_adi)).Append(",");
                                sb.Append(EscapeCsv(parca_adi_lzr)).Append(",");
                                sb.Append(EscapeCsv(parca_adi_ifs)).Append(",");
                                sb.Append(EscapeCsv(parca_sayisi)).Append(",");
                                sb.Append(EscapeCsv(cut_time)).Append(",");
                                sb.Append(EscapeCsv(plaka_olcusu));
                                sw.WriteLine(sb.ToString());
                                dataWritten++;
                            }

                            if (lineNum % BATCH_SIZE == 0)
                            {
                                GC.Collect(0, GCCollectionMode.Optimized);
                            }
                        }
                    }

                    totalLinesRead += lineNum;
                    totalDataWritten += dataWritten;
                    if (Info != null) Info($"  ? {lineNum} satýr okundu, {dataWritten} satýr yazýldý");
                }

                if (Info != null) Info($"CSV: Toplam {totalLinesRead} satýr okundu, {totalDataWritten} satýr yazýldý");
            }
        }

        private DateRange GetDateRangeForInterval(string interval)
        {
            DateTime today = DateTime.Now.Date;
            DateTime startDate, endDate;

            switch (interval)
            {
                case "Hepsi":
                    startDate = DateTime.MinValue;
                    endDate = DateTime.MaxValue;
                    break;
                case "Günlük":
                    startDate = today.AddDays(-1);
                    endDate = today.AddDays(-1);
                    break;
                case "Haftalýk":
                    startDate = today.AddDays(-7);
                    endDate = today.AddDays(-1);
                    break;
                case "Aylýk":
                    startDate = today.AddDays(-30);
                    endDate = today.AddDays(-1);
                    break;
                default:
                    startDate = today.AddDays(-7);
                    endDate = today.AddDays(-1);
                    break;
            }

            return new DateRange { StartDate = startDate, EndDate = endDate };
        }

        private class DateRange
        {
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
        }
    }
}
