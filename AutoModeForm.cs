using System;
using System.Windows.Forms;

namespace BDEReadWinForms
{
    public partial class AutoModeForm : Form
    {
        public AutoModeForm()
        {
            InitializeComponent();
            progressBar.Value = 0;
            txtLog.Clear();
        }

        public void AppendLog(string message)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.BeginInvoke(new Action(delegate
                {
                    txtLog.AppendText(message + Environment.NewLine);
                    txtLog.SelectionStart = txtLog.Text.Length;
                    txtLog.ScrollToCaret();
                }));
            }
            else
            {
                txtLog.AppendText(message + Environment.NewLine);
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        }

        public void SetProgress(int value)
        {
            if (progressBar.InvokeRequired)
            {
                progressBar.BeginInvoke(new Action(delegate
                {
                    progressBar.Value = Math.Max(0, Math.Min(100, value));
                }));
            }
            else
            {
                progressBar.Value = Math.Max(0, Math.Min(100, value));
            }
        }

        public void Close(bool success)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(delegate
                {
                    CloseInternal(success);
                }));
            }
            else
            {
                CloseInternal(success);
            }
        }

        private void CloseInternal(bool success)
        {
            if (success)
            {
                if (lblTitle.InvokeRequired)
                {
                    lblTitle.BeginInvoke(new Action(delegate
                    {
                        lblTitle.Text = "Rapor Oluþturuldu ?";
                        lblWait.Text = "Pencereyi kapatabilirsiniz...";
                    }));
                }
                else
                {
                    lblTitle.Text = "Rapor Oluþturuldu ?";
                    lblWait.Text = "Pencereyi kapatabilirsiniz...";
                }
                System.Threading.Thread.Sleep(1000);
                this.Close();
            }
            else
            {
                // Hata durumunda pencere açýk kalýr, kullanýcý hata mesajýný görebilir
            }
        }
    }

    partial class AutoModeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWait;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWait = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.txtLog = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Size = new System.Drawing.Size(576, 30);
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "BDE Log Raporu Oluþturuluyor...";

            // lblWait
            this.lblWait.Location = new System.Drawing.Point(12, 45);
            this.lblWait.Size = new System.Drawing.Size(576, 20);
            this.lblWait.Font = new System.Drawing.Font("Arial", 12);
            this.lblWait.Text = "Lütfen bekleyin...";

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 70);
            this.progressBar.Size = new System.Drawing.Size(576, 20);

            // txtLog
            this.txtLog.Location = new System.Drawing.Point(12, 100);
            this.txtLog.Multiline = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(576, 220);
            this.txtLog.Font = new System.Drawing.Font("Courier New", 9);

            // AutoModeForm
            this.ClientSize = new System.Drawing.Size(600, 340);
            try
            {
                // Icon dosyasýný proje klasöründen yükle
                string iconPath = System.IO.Path.Combine(
                    System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),
                    "Resources", "CNC_Log_to_Excel.ico"
                );
                if (System.IO.File.Exists(iconPath))
                {
                    this.Icon = new System.Drawing.Icon(iconPath);
                }
                else
                {
                    // Icon dosyasý bulunamazsa, EXE'den çýkar
                    this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
                }
            }
            catch
            {
                // Hata durumunda sessizce devam et
            }
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWait);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.txtLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "BDE Log Raporu - Otomatik Mod";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
