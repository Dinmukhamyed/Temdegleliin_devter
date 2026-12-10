using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Temdegleliin_devter

{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private MenuStrip menuStrip1 = null!;
        private ToolStrip toolStrip1 = null!;
        private TabControl tabNotes = null!;
        private StatusStrip statusStrip1 = null!;
        private ToolStripStatusLabel lblStatus = null!;
        private ToolStripStatusLabel lblPosition = null!;

        private ToolStripMenuItem mnuFile = null!;
        private ToolStripMenuItem mnuNewTab = null!;
        private ToolStripMenuItem mnuOpen = null!;
        private ToolStripMenuItem mnuSave = null!;
        private ToolStripSeparator sepFile1 = null!;
        private ToolStripMenuItem mnuExit = null!;

        private ToolStripMenuItem mnuEdit = null!;
        private ToolStripMenuItem mnuUndo = null!;
        private ToolStripMenuItem mnuRedo = null!;
        private ToolStripSeparator sepEdit1 = null!;
        private ToolStripMenuItem mnuCut = null!;
        private ToolStripMenuItem mnuCopy = null!;
        private ToolStripMenuItem mnuPaste = null!;

        private ToolStripMenuItem mnuView = null!;
        private ToolStripMenuItem mnuWebApp = null!;
        private ToolStripMenuItem mnuWindow = null!;
        private ToolStripMenuItem mnuHelp = null!;
        private ToolStripMenuItem mnuAboutMenu = null!;
        private ToolStripMenuItem mnuOther = null!;

        private ToolStripButton btnNew = null!;
        private ToolStripButton btnOpen = null!;
        private ToolStripButton btnSave = null!;
        private ToolStripSeparator sepTool1 = null!;
        private ToolStripButton btnCut = null!;
        private ToolStripButton btnCopy = null!;
        private ToolStripButton btnPaste = null!;
        private ToolStripLabel toolSpacer = null!;
        private ToolStripButton btnMyInfo = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            mnuFile = new ToolStripMenuItem();
            mnuNewTab = new ToolStripMenuItem();
            mnuOpen = new ToolStripMenuItem();
            mnuSave = new ToolStripMenuItem();
            sepFile1 = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuEdit = new ToolStripMenuItem();
            mnuUndo = new ToolStripMenuItem();
            mnuRedo = new ToolStripMenuItem();
            sepEdit1 = new ToolStripSeparator();
            mnuCut = new ToolStripMenuItem();
            mnuCopy = new ToolStripMenuItem();
            mnuPaste = new ToolStripMenuItem();
            mnuView = new ToolStripMenuItem();
            mnuWebApp = new ToolStripMenuItem();
            mnuWindow = new ToolStripMenuItem();
            mnuHelp = new ToolStripMenuItem();
            mnuAboutMenu = new ToolStripMenuItem();
            mnuOther = new ToolStripMenuItem();

            toolStrip1 = new ToolStrip();
            btnNew = new ToolStripButton();
            btnOpen = new ToolStripButton();
            btnSave = new ToolStripButton();
            sepTool1 = new ToolStripSeparator();
            btnCut = new ToolStripButton();
            btnCopy = new ToolStripButton();
            btnPaste = new ToolStripButton();
            toolSpacer = new ToolStripLabel();
            btnMyInfo = new ToolStripButton();

            tabNotes = new TabControl();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            lblPosition = new ToolStripStatusLabel();

            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                mnuFile, mnuEdit, mnuView, mnuWebApp, mnuWindow, mnuHelp, mnuOther
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(960, 25);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            // mnuFile
            mnuFile.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuNewTab, mnuOpen, mnuSave, sepFile1, mnuExit
            });
            mnuFile.Name = "mnuFile";
            mnuFile.Text = "Файл";

            mnuNewTab.Name = "mnuNewTab";
            mnuNewTab.Text = "Шинэ таб";
            mnuNewTab.Click += mnuNewTab_Click;

            mnuOpen.Name = "mnuOpen";
            mnuOpen.Text = "Нээх...";
            mnuOpen.Click += mnuOpen_Click;

            mnuSave.Name = "mnuSave";
            mnuSave.Text = "Хадгалах";
            mnuSave.Click += mnuSave_Click;

            sepFile1.Name = "sepFile1";

            mnuExit.Name = "mnuExit";
            mnuExit.Text = "Гарах";
            mnuExit.Click += mnuExit_Click;

            // mnuEdit
            mnuEdit.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuUndo, mnuRedo, sepEdit1, mnuCut, mnuCopy, mnuPaste
            });
            mnuEdit.Name = "mnuEdit";
            mnuEdit.Text = "Засвар";

            mnuUndo.Name = "mnuUndo";
            mnuUndo.Text = "Буцаах (Undo)";
            mnuUndo.Click += mnuUndo_Click;

            mnuRedo.Name = "mnuRedo";
            mnuRedo.Text = "Давтах (Redo)";
            mnuRedo.Click += mnuRedo_Click;

            sepEdit1.Name = "sepEdit1";

            mnuCut.Name = "mnuCut";
            mnuCut.Text = "Хайчлах (Cut)";
            mnuCut.Click += mnuCut_Click;

            mnuCopy.Name = "mnuCopy";
            mnuCopy.Text = "Хуулах (Copy)";
            mnuCopy.Click += mnuCopy_Click;

            mnuPaste.Name = "mnuPaste";
            mnuPaste.Text = "Буулгах (Paste)";
            mnuPaste.Click += mnuPaste_Click;

            // mnuView
            mnuView.Name = "mnuView";
            mnuView.Text = "Үзэх";

            // mnuWebApp
            mnuWebApp.Name = "mnuWebApp";
            mnuWebApp.Text = "Вэб Апп";

            // mnuWindow
            mnuWindow.Name = "mnuWindow";
            mnuWindow.Text = "Цонх";

            // mnuHelp
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuAboutMenu });
            mnuHelp.Name = "mnuHelp";
            mnuHelp.Text = "Тусламж";

            mnuAboutMenu.Name = "mnuAboutMenu";
            mnuAboutMenu.Text = "Програмын тухай (About)";
            mnuAboutMenu.Click += mnuAboutMenu_Click;

            // mnuOther
            mnuOther.Name = "mnuOther";
            mnuOther.Text = "Бусад";

            // toolStrip1
            toolStrip1.Items.AddRange(new ToolStripItem[]
            {
                btnNew, btnOpen, btnSave, sepTool1, btnCut, btnCopy, btnPaste, toolSpacer, btnMyInfo
            });
            toolStrip1.Location = new Point(0, 25);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(960, 27);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            toolStrip1.Resize += toolStrip1_Resize;

            btnNew.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnNew.Name = "btnNew";
            btnNew.Text = "Шинэ";
            btnNew.Click += btnNew_Click;

            btnOpen.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnOpen.Name = "btnOpen";
            btnOpen.Text = "Нээх";
            btnOpen.Click += btnOpen_Click;

            btnSave.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnSave.Name = "btnSave";
            btnSave.Text = "Хадгалах";
            btnSave.Click += btnSave_Click;

            sepTool1.Name = "sepTool1";

            btnCut.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCut.Name = "btnCut";
            btnCut.Text = "Cut";
            btnCut.Click += btnCut_Click;

            btnCopy.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnCopy.Name = "btnCopy";
            btnCopy.Text = "Copy";
            btnCopy.Click += btnCopy_Click;

            btnPaste.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnPaste.Name = "btnPaste";
            btnPaste.Text = "Paste";
            btnPaste.Click += btnPaste_Click;

            toolSpacer.AutoSize = false;
            toolSpacer.Name = "toolSpacer";
            toolSpacer.Text = "";
            toolSpacer.Width = 420;

            btnMyInfo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            btnMyInfo.Name = "btnMyInfo";
            btnMyInfo.Text = "Миний мэдээлэл";
            btnMyInfo.Click += btnMyInfo_Click;

            // tabNotes
            tabNotes.Dock = DockStyle.Fill;
            tabNotes.Location = new Point(0, 52);
            tabNotes.Name = "tabNotes";
            tabNotes.SelectedIndex = 0;
            tabNotes.Size = new Size(960, 544);
            tabNotes.TabIndex = 2;
            tabNotes.SelectedIndexChanged += tabNotes_SelectedIndexChanged;

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus, lblPosition });
            statusStrip1.Location = new Point(0, 596);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(960, 24);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";

            lblStatus.Name = "lblStatus";
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            lblPosition.Name = "lblPosition";
            lblPosition.Text = "Мөр: 1 Багана: 1 Line: 1";

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 620);
            Controls.Add(tabNotes);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Тэмдэглэлийн дэвтэр";

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}