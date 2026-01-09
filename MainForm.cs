using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDEReadWinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            // Varsayılan ayarlar
            txtLogPath.Text = "";
            txtXlsxPath.Text = "";
            chkAutoRename.Checked = true;
            chkDateRange.Checked = false;
            dtpStartDate.Value = DateTime.Now.AddDays(-7);
            dtpEndDate.Value = DateTime.Now;
        }

        private void btnSelectLog_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Filter = "Log dosyası (*.log)|*.log|Tümü (*.*)|*.*";
                if (d.ShowDialog() == DialogResult.OK)
                    txtLogPath.Text = d.FileName;
            }
        }

        private void btnSelectXlsx_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = "Excel dosyası (*.xlsx)|*.xlsx|CSV (*.csv)|*.csv";
                d.DefaultExt = "xlsx";
                if (d.ShowDialog() == DialogResult.OK)
                    txtXlsxPath.Text = d.FileName;
            }
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            using (MergeForm mf = new MergeForm())
            {
                mf.StartPosition = FormStartPosition.CenterParent;
                // Modal olarak aç
                mf.ShowDialog(this);
            }
        }

        private void tsmiTerminalSettings_Click(object sender, EventArgs e)
        {
            using (TerminalSettingsForm tsf = new TerminalSettingsForm())
            {
                tsf.StartPosition = FormStartPosition.CenterParent;
                tsf.ShowDialog(this);
            }
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            string aboutText = "BDE Log Okuyucu\n\n" +
                               "Sürüm: 1.0.0\n\n" +
                               "Geliştirici: Yetkin AYDIN\n" +
                               "E-posta: yetkina@gmail.com\n" +
                               "Telefon: +90 (545) 540 3553\n\n" +
                               "© 2025 Tüm Hakları Saklıdır.\n" +
                               "İzinsiz kullanılması, kopyalanması ve dağıtılması yasaktır.";
            
            MessageBox.Show(aboutText, "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string logPath = txtLogPath.Text.Trim();
            string xlsxPath = txtXlsxPath.Text.Trim();

            if (string.IsNullOrEmpty(logPath) || !File.Exists(logPath))
            {
                MessageBox.Show("Geçerli bir .log dosyası seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(xlsxPath))
            {
                MessageBox.Show("Kaydedilecek Excel dosyası seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tarih aralığı kontrolü
            DateTime? startDate = null, endDate = null;
            if (chkDateRange.Checked)
            {
                startDate = dtpStartDate.Value.Date;
                endDate = dtpEndDate.Value.Date;
                if (startDate > endDate)
                {
                    MessageBox.Show("Başlangıç tarihi, bitiş tarihinden önce olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // UI kilitle
            btnStart.Enabled = false;
            btnMerge.Enabled = false;
            progressBar.Value = 0;
            lblStatus.Text = "İşlem başlatıldı...";

            // Arkaplanda çalıştır
            Task.Factory.StartNew(() =>
            {
                try
                {
                    var proc = new BdeProcessor();
                    proc.Info += new Action<string>((s) => AppendLogThreadSafe(s));
                    proc.Progress += new Action<int>((p) => SetProgressThreadSafe(p));
                    proc.Step += new Action<string>((s) => SetStepThreadSafe(s));
                    proc.Timing += new Action<string>((s) => AppendLogThreadSafe(s));

                    proc.ProcessPipeline(logPath, xlsxPath, startDate, endDate);

                    // Auto-rename önerisi:
                    if (chkAutoRename.Checked)
                    {
                        try
                        {
                            string sug = proc.SuggestNameFromFirstLastDates(xlsxPath);
                            if (!string.IsNullOrEmpty(sug))
                            {
                                string folder = Path.GetDirectoryName(xlsxPath);
                                string target = Path.Combine(folder, sug);
                                target = MakeUniquePath(target);
                                if (!string.Equals(Path.GetFullPath(target), Path.GetFullPath(xlsxPath), StringComparison.InvariantCultureIgnoreCase))
                                {
                                    File.Move(xlsxPath, target);
                                    SetXlsxPathThreadSafe(target);
                                    AppendLogThreadSafe("Excel yeniden adlandırıldı → " + target);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            AppendLogThreadSafe("Ad önerilemedi: " + ex.Message);
                        }
                    }

                    AppendLogThreadSafe("İşlem bitti ✅");
                    MessageBoxShowThreadSafe("Bitti", "İşlem tamamlandı!");
                }
                catch (Exception ex)
                {
                    AppendLogThreadSafe("Hata: " + ex.Message);
                    MessageBoxShowThreadSafe("Hata", ex.Message);
                }
                finally
                {
                    // UI aç
                    this.Invoke(new Action(() =>
                    {
                        btnStart.Enabled = true;
                        btnMerge.Enabled = true;
                        lblStatus.Text = "Hazır.";
                        progressBar.Value = 100;
                    }));
                }
            });
        }

        private void chkDateRange_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = chkDateRange.Checked;
            dtpStartDate.Enabled = enabled;
            dtpEndDate.Enabled = enabled;
            lblStartDate.Enabled = enabled;
            lblEndDate.Enabled = enabled;
        }

        #region UI thread-safe helpers
        private void AppendLogThreadSafe(string s)
        {
            if (txtInfo.InvokeRequired)
            {
                txtInfo.BeginInvoke((System.Action)(() => { txtInfo.AppendText(s + Environment.NewLine); txtInfo.SelectionStart = txtInfo.Text.Length; txtInfo.ScrollToCaret(); }));
            }
            else
            {
                txtInfo.AppendText(s + Environment.NewLine);
                txtInfo.SelectionStart = txtInfo.Text.Length; txtInfo.ScrollToCaret();
            }
        }

        private void SetProgressThreadSafe(int p)
        {
            if (progressBar.InvokeRequired)
                progressBar.BeginInvoke((System.Action)(() => progressBar.Value = System.Math.Max(0, System.Math.Min(100, p))));
            else
                progressBar.Value = System.Math.Max(0, System.Math.Min(100, p));
        }

        private void SetStepThreadSafe(string s)
        {
            if (lblStep.InvokeRequired)
                lblStep.BeginInvoke((System.Action)(() => lblStep.Text = "Adım/Dosya: " + s));
            else
                lblStep.Text = "Adım/Dosya: " + s;
        }

        private void MessageBoxShowThreadSafe(string caption, string msg)
        {
            if (this.InvokeRequired)
                this.BeginInvoke((System.Action)(() => MessageBox.Show(this, msg, caption, MessageBoxButtons.OK, MessageBoxIcon.Information)));
            else
                MessageBox.Show(this, msg, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        private string MakeUniquePath(string path)
        {
            if (!System.IO.File.Exists(path)) return path;
            string dir = Path.GetDirectoryName(path);
            string baseName = Path.GetFileNameWithoutExtension(path);
            string ext = Path.GetExtension(path);
            int k = 1;
            while (true)
            {
                string cand = System.IO.Path.Combine(dir, $"{baseName} ({k}){ext}");
                if (!System.IO.File.Exists(cand)) return cand;
                k++;
            }
        }

        private void SetXlsxPathThreadSafe(string p)
        {
            if (txtXlsxPath.InvokeRequired)
                txtXlsxPath.BeginInvoke((System.Action)(() => txtXlsxPath.Text = p));
            else
                txtXlsxPath.Text = p;
        }
    }
}
