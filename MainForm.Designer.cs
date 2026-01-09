namespace BDEReadWinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem tsmiSettings;
        private System.Windows.Forms.ToolStripMenuItem tsmiTerminalSettings;
        private System.Windows.Forms.ToolStripMenuItem tsmiAbout;
        private System.Windows.Forms.TextBox txtLogPath;
        private System.Windows.Forms.Button btnSelectLog;
        private System.Windows.Forms.TextBox txtXlsxPath;
        private System.Windows.Forms.Button btnSelectXlsx;
        private System.Windows.Forms.Button btnMerge;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.CheckBox chkAutoRename;
        private System.Windows.Forms.CheckBox chkDateRange;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.TextBox txtInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.tsmiSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTerminalSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.txtLogPath = new System.Windows.Forms.TextBox();
            this.btnSelectLog = new System.Windows.Forms.Button();
            this.txtXlsxPath = new System.Windows.Forms.TextBox();
            this.btnSelectXlsx = new System.Windows.Forms.Button();
            this.btnMerge = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.chkAutoRename = new System.Windows.Forms.CheckBox();
            this.chkDateRange = new System.Windows.Forms.CheckBox();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblStep = new System.Windows.Forms.Label();
            this.txtInfo = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // menuStrip
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsmiSettings, this.tsmiAbout });

            // tsmiSettings
            this.tsmiSettings.Text = "Ayarlar";
            this.tsmiSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsmiTerminalSettings });

            // tsmiTerminalSettings
            this.tsmiTerminalSettings.Text = "Terminal Ayarları";
            this.tsmiTerminalSettings.Click += new System.EventHandler(this.tsmiTerminalSettings_Click);

            // tsmiAbout
            this.tsmiAbout.Text = "Hakkında";
            this.tsmiAbout.Click += new System.EventHandler(this.tsmiAbout_Click);

            // txtLogPath
            this.txtLogPath.Location = new System.Drawing.Point(12, 40);
            this.txtLogPath.Size = new System.Drawing.Size(640, 22);
            // btnSelectLog
            this.btnSelectLog.Location = new System.Drawing.Point(660, 38);
            this.btnSelectLog.Size = new System.Drawing.Size(80, 26);
            this.btnSelectLog.Text = "Seç...";
            this.btnSelectLog.Click += new System.EventHandler(this.btnSelectLog_Click);
            // txtXlsxPath
            this.txtXlsxPath.Location = new System.Drawing.Point(12, 72);
            this.txtXlsxPath.Size = new System.Drawing.Size(640, 22);
            // btnSelectXlsx
            this.btnSelectXlsx.Location = new System.Drawing.Point(660, 70);
            this.btnSelectXlsx.Size = new System.Drawing.Size(80, 26);
            this.btnSelectXlsx.Text = "Seç...";
            this.btnSelectXlsx.Click += new System.EventHandler(this.btnSelectXlsx_Click);
            // chkAutoRename
            this.chkAutoRename.Location = new System.Drawing.Point(12, 102);
            this.chkAutoRename.Size = new System.Drawing.Size(300, 22);
            this.chkAutoRename.Text = "İşlem bittiğinde Excel adını öner";
            // chkDateRange
            this.chkDateRange.Location = new System.Drawing.Point(12, 130);
            this.chkDateRange.Size = new System.Drawing.Size(200, 22);
            this.chkDateRange.Text = "Tarih aralığı filtrele";
            this.chkDateRange.CheckedChanged += new System.EventHandler(this.chkDateRange_CheckedChanged);
            // lblStartDate
            this.lblStartDate.Location = new System.Drawing.Point(30, 158);
            this.lblStartDate.Size = new System.Drawing.Size(100, 18);
            this.lblStartDate.Text = "Başlangıç Tarihi:";
            this.lblStartDate.Enabled = false;
            // dtpStartDate
            this.dtpStartDate.Location = new System.Drawing.Point(140, 156);
            this.dtpStartDate.Size = new System.Drawing.Size(180, 22);
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Enabled = false;
            // lblEndDate
            this.lblEndDate.Location = new System.Drawing.Point(360, 158);
            this.lblEndDate.Size = new System.Drawing.Size(80, 18);
            this.lblEndDate.Text = "Bitiş Tarihi:";
            this.lblEndDate.Enabled = false;
            // dtpEndDate
            this.dtpEndDate.Location = new System.Drawing.Point(450, 156);
            this.dtpEndDate.Size = new System.Drawing.Size(180, 22);
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Enabled = false;
            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 186);
            this.progressBar.Size = new System.Drawing.Size(728, 18);
            // lblStep
            this.lblStep.Location = new System.Drawing.Point(12, 208);
            this.lblStep.Size = new System.Drawing.Size(728, 18);
            this.lblStep.Text = "Adım/Dosya: -";
            // txtInfo
            this.txtInfo.Location = new System.Drawing.Point(12, 234);
            this.txtInfo.Multiline = true;
            this.txtInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInfo.ReadOnly = true;
            this.txtInfo.Size = new System.Drawing.Size(728, 276);
            // btnMerge
            this.btnMerge.Location = new System.Drawing.Point(12, 520);
            this.btnMerge.Size = new System.Drawing.Size(140, 36);
            this.btnMerge.Text = "Log Birleştir";
            this.btnMerge.Click += new System.EventHandler(this.btnMerge_Click);
            // btnStart
            this.btnStart.Location = new System.Drawing.Point(600, 520);
            this.btnStart.Size = new System.Drawing.Size(140, 36);
            this.btnStart.Text = "Başlat";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(170, 528);
            this.lblStatus.Size = new System.Drawing.Size(420, 20);
            this.lblStatus.Text = "Hazır.";

            // MainForm
            this.ClientSize = new System.Drawing.Size(752, 568);
            this.MainMenuStrip = this.menuStrip;
            try
            {
                // Icon dosyasını proje klasöründen yükle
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
                    // Icon dosyası bulunamazsa, EXE'den çıkar
                    this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
                }
            }
            catch
            {
                // Hata durumunda sessizce devam et
            }
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.txtLogPath);
            this.Controls.Add(this.btnSelectLog);
            this.Controls.Add(this.txtXlsxPath);
            this.Controls.Add(this.btnSelectXlsx);
            this.Controls.Add(this.chkAutoRename);
            this.Controls.Add(this.chkDateRange);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblStep);
            this.Controls.Add(this.txtInfo);
            this.Controls.Add(this.btnMerge);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "BDE Log Okuyucu → Excel";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
