
using System.Drawing;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Temdegleliin_devter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;
        private ToolStrip toolStrip1;
        private TabControl tabControl1;
        private StatusStrip statusStrip1;

        private ToolStripStatusLabel lblReady;
        private ToolStripStatusLabel lblLine;
        private ToolStripStatusLabel lblColumn;

        private ToolStripMenuItem mnuFile;
        private ToolStripMenuItem mnuNew;
        private ToolStripMenuItem mnuOpen;
        private ToolStripMenuItem mnuSave;
        private ToolStripMenuItem mnuSaveAs;
        private ToolStripMenuItem mnuPrint;
        private ToolStripMenuItem mnuExit;

        private ToolStripMenuItem mnuEdit;
        private ToolStripMenuItem mnuUndo;
        private ToolStripMenuItem mnuRedo;
        private ToolStripMenuItem mnuCut;
        private ToolStripMenuItem mnuCopy;
        private ToolStripMenuItem mnuPaste;
        private ToolStripMenuItem mnuSelectAll;

        private ToolStripMenuItem mnuView;
        private ToolStripMenuItem mnuFont;
        private ToolStripMenuItem mnuWordWrap;
        private ToolStripMenuItem mnuFind;
        private ToolStripMenuItem mnuWeb;
        private ToolStripMenuItem mnuWindow;
        private ToolStripMenuItem mnuHelp;
        private ToolStripMenuItem mnuAbout;
        private ToolStripMenuItem mnuOther;

        private ToolStripButton btnNew;
        private ToolStripButton btnOpen;
        private ToolStripButton btnSave;
        private ToolStripButton btnPrint;
        private ToolStripButton btnCut;
        private ToolStripButton btnCopy;
        private ToolStripButton btnPaste;
        private ToolStripButton btnUndo;
        private ToolStripButton btnRedo;
        private ToolStripButton btnFind;
        private ToolStripButton btnInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            menuStrip1 = new MenuStrip();
            toolStrip1 = new ToolStrip();
            tabControl1 = new TabControl();
            statusStrip1 = new StatusStrip();

            lblReady = new ToolStripStatusLabel();
            lblLine = new ToolStripStatusLabel();
            lblColumn = new ToolStripStatusLabel();

            mnuFile = new ToolStripMenuItem("Файл");
            mnuNew = new ToolStripMenuItem("Шинэ");
            mnuOpen = new ToolStripMenuItem("Нээх");
            mnuSave = new ToolStripMenuItem("Хадгалах");
            mnuSaveAs = new ToolStripMenuItem("Өөр нэрээр хадгалах");
            mnuPrint = new ToolStripMenuItem("Хэвлэх");
            mnuExit = new ToolStripMenuItem("Гарах");

            mnuEdit = new ToolStripMenuItem("Засвар");
            mnuUndo = new ToolStripMenuItem("Буцаах");
            mnuRedo = new ToolStripMenuItem("Дахин хийх");
            mnuCut = new ToolStripMenuItem("Хайчлах");
            mnuCopy = new ToolStripMenuItem("Хуулах");
            mnuPaste = new ToolStripMenuItem("Буулгах");
            mnuSelectAll = new ToolStripMenuItem("Бүгдийг сонгох");

            mnuView = new ToolStripMenuItem("Үзэх");
            mnuFont = new ToolStripMenuItem("Фонт өөрчлөх");
            mnuWordWrap = new ToolStripMenuItem("Үг мөр шилжүүлэх");
            mnuFind = new ToolStripMenuItem("Хайх");

            mnuWeb = new ToolStripMenuItem("Вэб Апп");
            mnuWindow = new ToolStripMenuItem("Цонх");
            mnuHelp = new ToolStripMenuItem("Тусламж");
            mnuAbout = new ToolStripMenuItem("About");
            mnuOther = new ToolStripMenuItem("Бусад");

            btnNew = new ToolStripButton("Шинэ");
            btnOpen = new ToolStripButton("Нээх");
            btnSave = new ToolStripButton("Хадгалах");
            btnPrint = new ToolStripButton("Хэвлэх");
            btnCut = new ToolStripButton("Хайчлах");
            btnCopy = new ToolStripButton("Хуулах");
            btnPaste = new ToolStripButton("Буулгах");
            btnUndo = new ToolStripButton("↶");
            btnRedo = new ToolStripButton("↷");
            btnFind = new ToolStripButton("Хайх");

            // МИНИЙ МЭДЭЭЛЭЛ ТОВЧ
            btnInfo = new ToolStripButton("Миний мэдээлэл");
            btnInfo.Alignment = ToolStripItemAlignment.Right;

            // FORM
            SuspendLayout();

            Text = "Тэмдэглэлийн дэвтэр";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(920, 580);
            MinimumSize = new System.Drawing.Size(650, 400);
            BackColor = System.Drawing.Color.White;
            Font = new System.Drawing.Font("Arial", 10);

            // FILE MENU
            mnuFile.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuNew,
                mnuOpen,
                new ToolStripSeparator(),
                mnuSave,
                mnuSaveAs,
                new ToolStripSeparator(),
                mnuPrint,
                new ToolStripSeparator(),
                mnuExit
            });

            // EDIT MENU
            mnuEdit.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuUndo,
                mnuRedo,
                new ToolStripSeparator(),
                mnuCut,
                mnuCopy,
                mnuPaste,
                new ToolStripSeparator(),
                mnuSelectAll
            });

            // VIEW MENU
            mnuView.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuFont,
                mnuWordWrap,
                mnuFind
            });

            // HELP MENU
            mnuHelp.DropDownItems.Add(mnuAbout);

            menuStrip1.Items.AddRange(new ToolStripItem[]
            {
                mnuFile,
                mnuEdit,
                mnuView,
                mnuWeb,
                mnuWindow,
                mnuHelp,
                mnuOther
            });

            menuStrip1.Dock = DockStyle.Top;
            menuStrip1.Font = new System.Drawing.Font("Arial", 10);

            // TOOLBAR
            toolStrip1.Items.AddRange(new ToolStripItem[]
            {
                btnNew,
                btnOpen,
                btnSave,
                new ToolStripSeparator(),
                btnPrint,
                new ToolStripSeparator(),
                btnCut,
                btnCopy,
                btnPaste,
                new ToolStripSeparator(),
                btnUndo,
                btnRedo,
                new ToolStripSeparator(),
                btnFind,
                btnInfo
            });

            toolStrip1.Dock = DockStyle.Top;
            toolStrip1.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            toolStrip1.Font = new System.Drawing.Font("Arial", 9);
            toolStrip1.BackColor = System.Drawing.Color.WhiteSmoke;

            // МЭДЭЭЛЭЛ ТОВЧИЙН ҮЙЛДЭЛ
            btnInfo.Click += (s, e) => ShowAbout();

            // TAB CONTROL
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new System.Drawing.Font("Arial", 10);
            tabControl1.Multiline = false;

            // STATUS BAR
            statusStrip1.Dock = DockStyle.Bottom;
            statusStrip1.Items.AddRange(new ToolStripItem[]
            {
                lblReady,
                new ToolStripStatusLabel() { Spring = true },
                lblLine,
                lblColumn
            });

            lblReady.Text = "Ready";
            lblLine.Text = "Line: 1";
            lblColumn.Text = "Багана: 1";

            // CONTROLS
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);

            MainMenuStrip = menuStrip1;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
