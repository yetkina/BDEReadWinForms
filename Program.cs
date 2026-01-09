using System;
using System.Windows.Forms;
using System.Linq;

namespace BDEReadWinForms
{
    static class Program
    {
        /// <summary>
        /// Uygulama giriş noktası.
        /// Hedef framework: .NET Framework 4.0
        /// 
        /// Komut satırı kullanımı:
        /// BDEReadWinForms.exe          - Normal mod (GUI)
        /// BDEReadWinForms.exe -auto    - Otomatik mod (Terminal)
        /// BDEReadWinForms.exe -a       - Otomatik mod kısa (Terminal)
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Komut satırı argümanlarını kontrol et
            bool autoMode = (args.Length > 0) && (args[0].Equals("-auto", StringComparison.InvariantCultureIgnoreCase) || 
                                                   args[0].Equals("-a", StringComparison.InvariantCultureIgnoreCase));

            if (autoMode)
            {
                RunAutoMode();
            }
            else
            {
                Application.Run(new MainForm());
            }
        }

        static void RunAutoMode()
        {
            // Terminal ayarlarını yükle
            TerminalSettings settings = TerminalSettings.Load();

            // Ayarları doğrula
            if (string.IsNullOrWhiteSpace(settings.LogFolderPath) || 
                string.IsNullOrWhiteSpace(settings.ReportOutputFolder))
            {
                MessageBox.Show("Terminal ayarları eksik! Lütfen önce Ayarlar > Terminal Ayarları menüsünden ayarları yapılandırın.", 
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Auto Mode Form oluştur
            AutoModeForm autoForm = new AutoModeForm();

            // Log dosyasını hazırla
            System.IO.StreamWriter logWriter = null;
            string logFilePath = "";
            string startDate = DateTime.Now.ToString("dd.MM.yyyy");
            string startTime = "";
            string endTime = "";
            string logFolder = "";
            string reportFolder = "";
            string xlsxFileName = "";
            string result = "";
            
            if (settings.EnableLogging)
            {
                try
                {
                    startTime = DateTime.Now.ToString("HH:mm:ss");
                    
                    // Log dosyasını exe klasöründe oluştur
                    string appFolder = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string currentYear = DateTime.Now.Year.ToString();
                    logFilePath = System.IO.Path.Combine(appFolder, $"Terminal_Log-{currentYear}.csv");
                    
                    // Dosya varsa append, yoksa create
                    bool fileExists = System.IO.File.Exists(logFilePath);
                    logWriter = new System.IO.StreamWriter(logFilePath, true, System.Text.Encoding.UTF8);
                    
                    // İlk kez oluşturuyorsak header ekle
                    if (!fileExists)
                    {
                        logWriter.WriteLine("Başlama Tarihi;Başlama Saati;Bitiş Saati;Log Klasörü;Rapor Çıktı Klasörü;Dosya Adı;Sonuç");
                    }
                    logWriter.Flush();
                    
                    logFolder = settings.LogFolderPath;
                    reportFolder = settings.ReportOutputFolder;
                }
                catch { }
            }

            var finalLogWriter = logWriter;
            var finalStartDate = startDate;
            var finalStartTime = startTime;

            // Form gösterildiğinde işlemi başlat
            autoForm.Shown += (sender, e) =>
            {
                System.Threading.Tasks.Task.Factory.StartNew(() =>
                {
                    try
                    {
                        autoForm.AppendLog("■ BDE Log Raporu Oluşturuluyor...");
                        autoForm.SetProgress(5);

                        var processor = new BdeProcessor();
                        processor.ProcessPipelineAuto(
                            settings.LogFolderPath,
                            settings.ReportOutputFolder,
                            settings.ReportInterval,
                            new Action<string>(msg => autoForm.AppendLog(msg)),
                            new Action<int>(progress => autoForm.SetProgress(progress))
                        );

                        autoForm.SetProgress(100);
                        autoForm.AppendLog("");
                        autoForm.AppendLog("════════════════════════════════════════");
                        autoForm.AppendLog("Rapor Oluşturuldu ✓");
                        autoForm.AppendLog("Pencereyi kapatabilirsiniz...");
                        autoForm.AppendLog("════════════════════════════════════════");
                        
                        endTime = DateTime.Now.ToString("HH:mm:ss");
                        
                        // En yeni Excel dosyasını bul
                        string[] xlsxFiles = System.IO.Directory.GetFiles(settings.ReportOutputFolder, "BDE_*.xlsx", System.IO.SearchOption.TopDirectoryOnly);
                        if (xlsxFiles.Length > 0)
                        {
                            xlsxFileName = System.IO.Path.GetFileName(
                                xlsxFiles.OrderByDescending(f => System.IO.File.GetCreationTime(f)).First()
                            );
                        }
                        result = "✓ BAŞARILI";
                        
                        if (finalLogWriter != null)
                        {
                            finalLogWriter.WriteLine($"{finalStartDate};{finalStartTime};{endTime};{logFolder};{reportFolder};{xlsxFileName};{result}");
                            finalLogWriter.Close();
                        }
                        
                        autoForm.Close(settings.AutoCloseOnSuccess);
                    }
                    catch (Exception ex)
                    {
                        autoForm.AppendLog($"");
                        autoForm.AppendLog($"❌ Hata oluştu: {ex.Message}");
                        autoForm.AppendLog($"");
                        autoForm.AppendLog($"Pencereyi kapatmak için Enter'e basın...");
                        autoForm.SetProgress(0);
                        
                        endTime = DateTime.Now.ToString("HH:mm:ss");
                        result = "✗ HATA";
                        
                        if (finalLogWriter != null)
                        {
                            try
                            {
                                finalLogWriter.WriteLine($"{finalStartDate};{finalStartTime};{endTime};{logFolder};{reportFolder};{ex.Message};{result}");
                                finalLogWriter.Close();
                            }
                            catch { }
                        }
                        
                        System.Threading.Thread.Sleep(3000);
                        autoForm.Close(false);
                    }
                });
            };

            Application.Run(autoForm);
        }
    }
}
