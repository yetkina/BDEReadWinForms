using System;
using System.Windows.Forms;

namespace BDEReadWinForms
{
    public partial class TerminalSettingsForm : Form
    {
        private TerminalSettings _settings;

        public TerminalSettingsForm()
        {
            InitializeComponent();
            _settings = TerminalSettings.Load();
            LoadSettingsToUI();
        }

        private void LoadSettingsToUI()
        {
            txtLogFolder.Text = _settings.LogFolderPath;
            txtReportFolder.Text = _settings.ReportOutputFolder;
            
            cmbInterval.Items.Clear();
            cmbInterval.Items.Add("Hepsi");
            cmbInterval.Items.Add("Günlük");
            cmbInterval.Items.Add("Haftalýk");
            cmbInterval.Items.Add("Aylýk");
            
            int index = cmbInterval.Items.IndexOf(_settings.ReportInterval);
            cmbInterval.SelectedIndex = (index >= 0) ? index : 2;
            
            chkAutoClose.Checked = _settings.AutoCloseOnSuccess;
            chkEnableLogging.Checked = _settings.EnableLogging;
        }

        private void btnSelectLogFolder_Click(object sender, EventArgs e)
        {
            string selectedPath = SelectFolderVistaStyle("Log dosyalarýnýn bulunduðu klasörü seçin", false);
            if (!string.IsNullOrEmpty(selectedPath))
            {
                txtLogFolder.Text = selectedPath;
            }
        }

        private void btnSelectReportFolder_Click(object sender, EventArgs e)
        {
            string selectedPath = SelectFolderVistaStyle("Rapor dosyalarýnýn kaydedileceði klasörü seçin", true);
            if (!string.IsNullOrEmpty(selectedPath))
            {
                txtReportFolder.Text = selectedPath;
            }
        }

        private string SelectFolderVistaStyle(string description, bool canCreateNewFolder)
        {
            // Modern Dosya Gezgini tarzý klasör seçimi
            // OpenFileDialog'u folder seçme modunda kullanýyoruz
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = description;
                dialog.Filter = "Klasörler|\n|Tüm Dosyalar|*.*";
                dialog.CheckFileExists = false;
                dialog.CheckPathExists = true;
                dialog.FileName = "Klasör Seç";
                dialog.ValidateNames = false;
                dialog.Multiselect = false;
                dialog.AutoUpgradeEnabled = true;
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string path = dialog.FileName;
                    
                    // "Klasör Seç" metni kaldýr
                    if (path.EndsWith("\\Klasör Seç", StringComparison.InvariantCultureIgnoreCase))
                    {
                        path = path.Substring(0, path.Length - "\\Klasör Seç".Length);
                    }
                    else if (path.Equals("Klasör Seç", StringComparison.InvariantCultureIgnoreCase))
                    {
                        return null;
                    }
                    
                    // Dosya seçilmiþse klasörü al
                    if (System.IO.File.Exists(path))
                    {
                        path = System.IO.Path.GetDirectoryName(path);
                    }
                    
                    return path;
                }
            }
            
            return null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogFolder.Text))
            {
                MessageBox.Show("Log klasörü seçin", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtReportFolder.Text))
            {
                MessageBox.Show("Rapor klasörü seçin", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _settings.LogFolderPath = txtLogFolder.Text;
            _settings.ReportOutputFolder = txtReportFolder.Text;
            _settings.ReportInterval = cmbInterval.SelectedItem != null ? cmbInterval.SelectedItem.ToString() : "Hepsi";
            _settings.AutoCloseOnSuccess = chkAutoClose.Checked;
            _settings.EnableLogging = chkEnableLogging.Checked;
            _settings.Save();

            MessageBox.Show("Ayarlar kaydedildi", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    partial class TerminalSettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblLogFolder;
        private System.Windows.Forms.TextBox txtLogFolder;
        private System.Windows.Forms.Button btnSelectLogFolder;
        private System.Windows.Forms.Label lblReportFolder;
        private System.Windows.Forms.TextBox txtReportFolder;
        private System.Windows.Forms.Button btnSelectReportFolder;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.ComboBox cmbInterval;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox chkAutoClose;
        private System.Windows.Forms.CheckBox chkEnableLogging;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblLogFolder = new System.Windows.Forms.Label();
            this.txtLogFolder = new System.Windows.Forms.TextBox();
            this.btnSelectLogFolder = new System.Windows.Forms.Button();
            this.lblReportFolder = new System.Windows.Forms.Label();
            this.txtReportFolder = new System.Windows.Forms.TextBox();
            this.btnSelectReportFolder = new System.Windows.Forms.Button();
            this.lblInterval = new System.Windows.Forms.Label();
            this.cmbInterval = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkAutoClose = new System.Windows.Forms.CheckBox();
            this.chkEnableLogging = new System.Windows.Forms.CheckBox();

            this.SuspendLayout();

            // lblLogFolder
            this.lblLogFolder.Location = new System.Drawing.Point(12, 12);
            this.lblLogFolder.Size = new System.Drawing.Size(150, 18);
            this.lblLogFolder.Text = "Loglar Nerede:";

            // txtLogFolder
            this.txtLogFolder.Location = new System.Drawing.Point(12, 35);
            this.txtLogFolder.Size = new System.Drawing.Size(400, 22);
            this.txtLogFolder.ReadOnly = true;

            // btnSelectLogFolder
            this.btnSelectLogFolder.Location = new System.Drawing.Point(420, 33);
            this.btnSelectLogFolder.Size = new System.Drawing.Size(80, 26);
            this.btnSelectLogFolder.Text = "Seç...";
            this.btnSelectLogFolder.Click += new System.EventHandler(this.btnSelectLogFolder_Click);

            // lblReportFolder
            this.lblReportFolder.Location = new System.Drawing.Point(12, 75);
            this.lblReportFolder.Size = new System.Drawing.Size(200, 18);
            this.lblReportFolder.Text = "Rapor Kayýt Yeri (xlsx):";

            // txtReportFolder
            this.txtReportFolder.Location = new System.Drawing.Point(12, 98);
            this.txtReportFolder.Size = new System.Drawing.Size(400, 22);
            this.txtReportFolder.ReadOnly = true;

            // btnSelectReportFolder
            this.btnSelectReportFolder.Location = new System.Drawing.Point(420, 96);
            this.btnSelectReportFolder.Size = new System.Drawing.Size(80, 26);
            this.btnSelectReportFolder.Text = "Seç...";
            this.btnSelectReportFolder.Click += new System.EventHandler(this.btnSelectReportFolder_Click);

            // lblInterval
            this.lblInterval.Location = new System.Drawing.Point(12, 138);
            this.lblInterval.Size = new System.Drawing.Size(150, 18);
            this.lblInterval.Text = "Rapor Aralýðý:";

            // cmbInterval
            this.cmbInterval.Location = new System.Drawing.Point(12, 161);
            this.cmbInterval.Size = new System.Drawing.Size(200, 22);
            this.cmbInterval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(320, 220);
            this.btnSave.Size = new System.Drawing.Size(90, 36);
            this.btnSave.Text = "Kaydet";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(420, 220);
            this.btnCancel.Size = new System.Drawing.Size(90, 36);
            this.btnCancel.Text = "Ýptal";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // chkAutoClose
            this.chkAutoClose.Location = new System.Drawing.Point(12, 190);
            this.chkAutoClose.Size = new System.Drawing.Size(200, 24);
            this.chkAutoClose.Text = "Baþarýlý iþlemlerden sonra kapat";

            // chkEnableLogging
            this.chkEnableLogging.Location = new System.Drawing.Point(12, 220);
            this.chkEnableLogging.Size = new System.Drawing.Size(200, 24);
            this.chkEnableLogging.Text = "Günlüklemeyi etkinleþtir";

            // TerminalSettingsForm
            this.ClientSize = new System.Drawing.Size(520, 320);
            this.Controls.Add(this.lblLogFolder);
            this.Controls.Add(this.txtLogFolder);
            this.Controls.Add(this.btnSelectLogFolder);
            this.Controls.Add(this.lblReportFolder);
            this.Controls.Add(this.txtReportFolder);
            this.Controls.Add(this.btnSelectReportFolder);
            this.Controls.Add(this.lblInterval);
            this.Controls.Add(this.cmbInterval);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.chkAutoClose);
            this.Controls.Add(this.chkEnableLogging);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Text = "Terminal Ayarlarý";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
