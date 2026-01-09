namespace BDEReadWinForms
{
    partial class MergeForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox lstFiles;
        private System.Windows.Forms.Button btnAddFiles;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.TextBox txtOutPath;
        private System.Windows.Forms.Button btnChooseOut;
        private System.Windows.Forms.DateTimePicker dateTimePickerStart;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.CheckBox chkUseRange;
        private System.Windows.Forms.CheckBox chkDedup;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox txtLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstFiles = new System.Windows.Forms.ListBox();
            this.btnAddFiles = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.txtOutPath = new System.Windows.Forms.TextBox();
            this.btnChooseOut = new System.Windows.Forms.Button();
            this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.chkUseRange = new System.Windows.Forms.CheckBox();
            this.chkDedup = new System.Windows.Forms.CheckBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.txtLog = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // lstFiles
            this.lstFiles.Location = new System.Drawing.Point(12, 12);
            this.lstFiles.Size = new System.Drawing.Size(640, 160);
            // btnAddFiles
            this.btnAddFiles.Location = new System.Drawing.Point(660, 12);
            this.btnAddFiles.Size = new System.Drawing.Size(80, 26);
            this.btnAddFiles.Text = "Dosya Ekle...";
            this.btnAddFiles.Click += new System.EventHandler(this.btnAddFiles_Click);
            // btnRemove
            this.btnRemove.Location = new System.Drawing.Point(660, 44);
            this.btnRemove.Size = new System.Drawing.Size(80, 26);
            this.btnRemove.Text = "Seçileni Sil";
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // btnClear
            this.btnClear.Location = new System.Drawing.Point(660, 76);
            this.btnClear.Size = new System.Drawing.Size(80, 26);
            this.btnClear.Text = "Temizle";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // txtOutPath
            this.txtOutPath.Location = new System.Drawing.Point(12, 182);
            this.txtOutPath.Size = new System.Drawing.Size(640, 22);
            // btnChooseOut
            this.btnChooseOut.Location = new System.Drawing.Point(660, 180);
            this.btnChooseOut.Size = new System.Drawing.Size(80, 26);
            this.btnChooseOut.Text = "Kaydet...";
            this.btnChooseOut.Click += new System.EventHandler(this.btnChooseOut_Click);
            // dateTimePickerStart
            this.dateTimePickerStart.Location = new System.Drawing.Point(12, 212);
            this.dateTimePickerStart.Size = new System.Drawing.Size(120, 22);
            // dateTimePickerEnd
            this.dateTimePickerEnd.Location = new System.Drawing.Point(142, 212);
            this.dateTimePickerEnd.Size = new System.Drawing.Size(120, 22);
            // chkUseRange
            this.chkUseRange.Location = new System.Drawing.Point(12, 240);
            this.chkUseRange.Size = new System.Drawing.Size(200, 22);
            this.chkUseRange.Text = "Tarih aralığı kullan";
            // chkDedup
            this.chkDedup.Location = new System.Drawing.Point(220, 240);
            this.chkDedup.Size = new System.Drawing.Size(220, 22);
            this.chkDedup.Text = "Aynı satırları atla (benzersizleştir)";
            // btnRun
            this.btnRun.Location = new System.Drawing.Point(660, 520);
            this.btnRun.Size = new System.Drawing.Size(80, 30);
            this.btnRun.Text = "Birleştir";
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // progressBar
            this.progressBar.Location = new System.Drawing.Point(12, 520);
            this.progressBar.Size = new System.Drawing.Size(640, 18);
            // txtLog
            this.txtLog.Location = new System.Drawing.Point(12, 270);
            this.txtLog.Multiline = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.ReadOnly = true;
            this.txtLog.Size = new System.Drawing.Size(728, 240);

            // MergeForm
            this.ClientSize = new System.Drawing.Size(752, 562);
            this.Controls.Add(this.lstFiles);
            this.Controls.Add(this.btnAddFiles);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtOutPath);
            this.Controls.Add(this.btnChooseOut);
            this.Controls.Add(this.dateTimePickerStart);
            this.Controls.Add(this.dateTimePickerEnd);
            this.Controls.Add(this.chkUseRange);
            this.Controls.Add(this.chkDedup);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.txtLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Text = "BDE .log Birleştirici";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
