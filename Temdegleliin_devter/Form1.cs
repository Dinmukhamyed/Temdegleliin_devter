using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Temdegleliin_devter

{
    public partial class Form1 : Form
    {
        private int untitledCount = 1;

        public Form1()
        {
            InitializeComponent();
            AddNewTab("Тэмдэглэл" + untitledCount++ + ".txt", "", null);
            AdjustToolSpacer();
        }

        private void toolStrip1_Resize(object? sender, EventArgs e)
        {
            AdjustToolSpacer();
        }

        private void AdjustToolSpacer()
        {
            int usedWidth = btnNew.Width + btnOpen.Width + btnSave.Width +
                            sepTool1.Width + btnCut.Width + btnCopy.Width +
                            btnPaste.Width + btnMyInfo.Width + 30;
            toolSpacer.Width = Math.Max(10, toolStrip1.ClientSize.Width - usedWidth);
        }

        private void AddNewTab(string title, string content, string? filePath)
        {
            var rtb = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F),
                Text = content,
                BorderStyle = BorderStyle.None
            };

            var page = new TabPage(title)
            {
                Tag = new NoteMeta { FilePath = filePath, IsDirty = false }
            };
            page.Controls.Add(rtb);

            rtb.TextChanged += (s, e) =>
            {
                if (page.Tag is NoteMeta meta && !meta.IsDirty)
                {
                    meta.IsDirty = true;
                    if (!page.Text.EndsWith("*"))
                        page.Text += "*";
                }
                UpdatePositionLabel();
            };

            rtb.SelectionChanged += (s, e) => UpdatePositionLabel();
            rtb.KeyUp += (s, e) => UpdatePositionLabel();

            tabNotes.TabPages.Add(page);
            tabNotes.SelectedTab = page;
            UpdatePositionLabel();
        }

        private RichTextBox? ActiveEditor()
        {
            return tabNotes.SelectedTab?.Controls.OfType<RichTextBox>().FirstOrDefault();
        }

        private void OpenNoteFile()
        {
            using (var ofd = new OpenFileDialog { Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string text = File.ReadAllText(ofd.FileName);
                    AddNewTab(Path.GetFileName(ofd.FileName), text, ofd.FileName);
                    lblStatus.Text = "Opened: " + ofd.FileName;
                }
            }
        }

        private void SaveCurrentTab()
        {
            var page = tabNotes.SelectedTab;
            var rtb = ActiveEditor();
            if (page == null || rtb == null) return;

            var meta = page.Tag as NoteMeta ?? new NoteMeta();
            if (string.IsNullOrEmpty(meta.FilePath))
            {
                using (var sfd = new SaveFileDialog
                {
                    FileName = page.Text.TrimEnd('*'),
                    Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
                })
                {
                    if (sfd.ShowDialog() != DialogResult.OK) return;
                    meta.FilePath = sfd.FileName;
                }
            }

            File.WriteAllText(meta.FilePath, rtb.Text);
            meta.IsDirty = false;
            page.Tag = meta;
            page.Text = Path.GetFileName(meta.FilePath);
            lblStatus.Text = "Saved: " + meta.FilePath;
        }

        private void UpdatePositionLabel()
        {
            var rtb = ActiveEditor();
            if (rtb == null) return;

            int index = rtb.SelectionStart;
            int line = rtb.GetLineFromCharIndex(index) + 1;
            int firstCharInLine = rtb.GetFirstCharIndexFromLine(line - 1);
            int col = index - firstCharInLine + 1;

            lblPosition.Text = $"Мөр: {line} Багана: {col} Line: {line}";
        }

        private void ShowAboutDialog()
        {
            using (var dlg = new Form
            {
                Text = "About",
                Size = new Size(420, 310),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.Teal
            })
            {
                var lblInfo = new Label
                {
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                    Location = new Point(24, 20),
                    Size = new Size(360, 195),
                    Text = "Тэмдэглэлийн дэвтэр\n\n" +
                           "Version 1.0\n\n" +
                           "Copyright : © 2026\n\n" +
                           "Оюутан: М.Жахсылых\n" +
                           "Оюутны код: M.SW24D060"
                };

                var btnOk = new Button
                {
                    Text = "OK",
                    Size = new Size(90, 34),
                    Location = new Point(290, 222),
                    BackColor = Color.DarkCyan,
                    ForeColor = Color.White,
                    DialogResult = DialogResult.OK
                };

                dlg.Controls.Add(lblInfo);
                dlg.Controls.Add(btnOk);
                dlg.AcceptButton = btnOk;
                dlg.ShowDialog(this);
            }
        }

        private void mnuNewTab_Click(object? sender, EventArgs e) =>
            AddNewTab("Тэмдэглэл" + untitledCount++ + ".txt", "", null);

        private void mnuOpen_Click(object? sender, EventArgs e) => OpenNoteFile();
        private void mnuSave_Click(object? sender, EventArgs e) => SaveCurrentTab();
        private void mnuExit_Click(object? sender, EventArgs e) => Close();

        private void mnuUndo_Click(object? sender, EventArgs e) => ActiveEditor()?.Undo();
        private void mnuRedo_Click(object? sender, EventArgs e) => ActiveEditor()?.Redo();
        private void mnuCut_Click(object? sender, EventArgs e) => ActiveEditor()?.Cut();
        private void mnuCopy_Click(object? sender, EventArgs e) => ActiveEditor()?.Copy();
        private void mnuPaste_Click(object? sender, EventArgs e) => ActiveEditor()?.Paste();

        private void mnuAboutMenu_Click(object? sender, EventArgs e) => ShowAboutDialog();

        private void btnNew_Click(object? sender, EventArgs e) =>
            AddNewTab("Тэмдэглэл" + untitledCount++ + ".txt", "", null);

        private void btnOpen_Click(object? sender, EventArgs e) => OpenNoteFile();
        private void btnSave_Click(object? sender, EventArgs e) => SaveCurrentTab();
        private void btnCut_Click(object? sender, EventArgs e) => ActiveEditor()?.Cut();
        private void btnCopy_Click(object? sender, EventArgs e) => ActiveEditor()?.Copy();
        private void btnPaste_Click(object? sender, EventArgs e) => ActiveEditor()?.Paste();
        private void btnMyInfo_Click(object? sender, EventArgs e) => ShowAboutDialog();

        private void tabNotes_SelectedIndexChanged(object? sender, EventArgs e) => UpdatePositionLabel();

        private class NoteMeta
        {
            public string? FilePath { get; set; }
            public bool IsDirty { get; set; }
        }
    }
}