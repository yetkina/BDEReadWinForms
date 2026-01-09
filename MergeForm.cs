using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDEReadWinForms
{
    public partial class MergeForm : Form
    {
        private List<string> files = new List<string>();
        public MergeForm()
        {
            InitializeComponent();
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.CustomFormat = "dd.MM.yyyy";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.CustomFormat = "dd.MM.yyyy";
            chkUseRange.Checked = true;
            chkDedup.Checked = true;
        }

        private void btnAddFiles_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog d = new OpenFileDialog())
            {
                d.Multiselect = true;
                d.Filter = "Tüm BDE dosyaları (*bde*)|*bde*|Log dosyaları (*.log)|*.log|Tümü (*.*)|*.*";
                if (d.ShowDialog() == DialogResult.OK)
                {
                    foreach (var p in d.FileNames)
                    {
                        if (!files.Contains(p)) { files.Add(p); lstFiles.Items.Add(p); }
                    }
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            var sel = lstFiles.SelectedItems;
            List<int> idxs = new List<int>();
            foreach (var o in sel) idxs.Add(lstFiles.Items.IndexOf(o));
            idxs.Sort(); idxs.Reverse();
            foreach (var i in idxs)
            {
                files.RemoveAt(i);
                lstFiles.Items.RemoveAt(i);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            files.Clear(); lstFiles.Items.Clear();
        }

        private void btnChooseOut_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog d = new SaveFileDialog())
            {
                d.Filter = "Log dosyası (*.log)|*.log|Tümü (*.*)|*.*";
                d.DefaultExt = "log";
                if (d.ShowDialog() == DialogResult.OK) txtOutPath.Text = d.FileName;
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (!files.Any()) { MessageBox.Show("En az bir dosya seçin."); return; }
            if (string.IsNullOrEmpty(txtOutPath.Text)) { MessageBox.Show("Çıktı dosyası seçin."); return; }

            btnRun.Enabled = false;
            MergeProcessor proc = new MergeProcessor();
            proc.Log += (s) => AppendTextThreadSafe(s);
            proc.Progress += (p) => SetProgressThreadSafe(p);

            DateTime? start = chkUseRange.Checked ? dateTimePickerStart.Value.Date : (DateTime?)null;
            DateTime? end = chkUseRange.Checked ? dateTimePickerEnd.Value.Date.AddDays(1).AddSeconds(-1) : (DateTime?)null;

            Task.Factory.StartNew(() =>
            {
                try
                {
                    proc.Merge(files.ToArray(), txtOutPath.Text, start, end, chkDedup.Checked);
                    AppendTextThreadSafe("Birleştirme tamamlandı.");
                    MessageBoxShowThreadSafe("Tamam", "Birleştirme tamamlandı.\n\nÇıktı:\n" + txtOutPath.Text);
                }
                catch (Exception ex)
                {
                    AppendTextThreadSafe("Hata: " + ex.Message);
                    MessageBoxShowThreadSafe("Hata", ex.Message);
                }
                finally
                {
                    this.Invoke((Action)(() => btnRun.Enabled = true));
                }
            });
        }

        #region UI helpers
        private void AppendTextThreadSafe(string s)
        {
            if (txtLog.InvokeRequired) txtLog.BeginInvoke((System.Action)(() => { txtLog.AppendText(s + Environment.NewLine); txtLog.SelectionStart = txtLog.Text.Length; txtLog.ScrollToCaret(); }));
            else { txtLog.AppendText(s + Environment.NewLine); txtLog.SelectionStart = txtLog.Text.Length; txtLog.ScrollToCaret(); }
        }
        private void SetProgressThreadSafe(int p)
        {
            if (progressBar.InvokeRequired) progressBar.BeginInvoke((System.Action)(() => progressBar.Value = Math.Max(0, Math.Min(100,p))));
            else progressBar.Value = Math.Max(0, Math.Min(100,p));
        }
        private void MessageBoxShowThreadSafe(string cap, string msg)
        {
            if (this.InvokeRequired) this.BeginInvoke((System.Action)(() => MessageBox.Show(this, msg, cap, MessageBoxButtons.OK, MessageBoxIcon.Information)));
            else MessageBox.Show(this, msg, cap, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion
    }
}
