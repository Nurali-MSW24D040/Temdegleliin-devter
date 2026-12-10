
using System;
using System.Data.Common;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Temdegleliin_devter
{
    public partial class Form1 : Form
    {
        private PrintDocument printDocument = new PrintDocument();

        public Form1()
        {
            InitializeComponent();
            ConnectEvents();
            NewTab();
        }

        private RichTextBox CurrentEditor
        {
            get
            {
                if (tabControl1.SelectedTab == null)
                    return null;

                return tabControl1.SelectedTab.Controls[0] as RichTextBox;
            }
        }

        private void ConnectEvents()
        {
            mnuNew.Click += (s, e) => NewTab();
            mnuOpen.Click += (s, e) => OpenFile();
            mnuSave.Click += (s, e) => SaveFile();
            mnuSaveAs.Click += (s, e) => SaveFileAs();
            mnuExit.Click += (s, e) => Close();
            mnuAbout.Click += (s, e) => ShowAbout();

            mnuUndo.Click += (s, e) => CurrentEditor?.Undo();
            mnuRedo.Click += (s, e) => CurrentEditor?.Redo();
            mnuCut.Click += (s, e) => CurrentEditor?.Cut();
            mnuCopy.Click += (s, e) => CurrentEditor?.Copy();
            mnuPaste.Click += (s, e) => CurrentEditor?.Paste();
            mnuSelectAll.Click += (s, e) => CurrentEditor?.SelectAll();

            mnuFont.Click += (s, e) => ChangeFont();
            mnuFind.Click += (s, e) => FindText();
            mnuWordWrap.Click += (s, e) => ToggleWordWrap();
            mnuAbout.Click += (s, e) => ShowAbout();

            btnNew.Click += (s, e) => NewTab();
            btnOpen.Click += (s, e) => OpenFile();
            btnSave.Click += (s, e) => SaveFile();
            btnPrint.Click += (s, e) => PrintText();
            btnCut.Click += (s, e) => CurrentEditor?.Cut();
            btnCopy.Click += (s, e) => CurrentEditor?.Copy();
            btnPaste.Click += (s, e) => CurrentEditor?.Paste();
            btnUndo.Click += (s, e) => CurrentEditor?.Undo();
            btnRedo.Click += (s, e) => CurrentEditor?.Redo();
            btnFind.Click += (s, e) => FindText();

            tabControl1.SelectedIndexChanged += (s, e) => UpdateStatus();
        }

        // Шинэ тэмдэглэл үүсгэх
        private void NewTab()
        {
            TabPage page = new TabPage("Тэмдэглэл");

            RichTextBox editor = new RichTextBox();
            editor.Dock = DockStyle.Fill;
            editor.BorderStyle = BorderStyle.None;
            editor.Font = new Font("Arial", 11);
            editor.AcceptsTab = true;
            editor.WordWrap = true;

            editor.TextChanged += (s, e) =>
            {
                if (!page.Text.EndsWith("*"))
                    page.Text += "*";
            };

            editor.SelectionChanged += (s, e) => UpdateStatus();

            page.Tag = null;
            page.Controls.Add(editor);

            tabControl1.TabPages.Add(page);
            tabControl1.SelectedTab = page;

            editor.Focus();
            UpdateStatus();
        }

        // Файл нээх
        private void OpenFile()
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter =
                "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    NewTab();

                    RichTextBox editor = CurrentEditor;

                    if (Path.GetExtension(dialog.FileName).ToLower() == ".rtf")
                        editor.LoadFile(dialog.FileName);
                    else
                        editor.Text = File.ReadAllText(dialog.FileName, Encoding.UTF8);

                    TabPage page = tabControl1.SelectedTab;
                    page.Tag = dialog.FileName;
                    page.Text = Path.GetFileName(dialog.FileName);

                    editor.Focus();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Файл нээхэд алдаа гарлаа: " + ex.Message);
                }
            }
        }

        // Хадгалах
        private void SaveFile()
        {
            if (tabControl1.SelectedTab == null) return;

            string path = tabControl1.SelectedTab.Tag as string;

            if (string.IsNullOrEmpty(path))
            {
                SaveFileAs();
                return;
            }

            SaveToPath(path);
        }

        // Өөр нэрээр хадгалах
        private void SaveFileAs()
        {
            if (CurrentEditor == null) return;

            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter =
                "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf";

            dialog.FileName = "Тэмдэглэл.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                tabControl1.SelectedTab.Tag = dialog.FileName;
                SaveToPath(dialog.FileName);
            }
        }

        private void SaveToPath(string path)
        {
            try
            {
                if (Path.GetExtension(path).ToLower() == ".rtf")
                    CurrentEditor.SaveFile(path);
                else
                    File.WriteAllText(path, CurrentEditor.Text, Encoding.UTF8);

                TabPage page = tabControl1.SelectedTab;
                page.Text = Path.GetFileName(path);

                MessageBox.Show("Файл амжилттай хадгалагдлаа!",
                    "Мэдээлэл", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа: " + ex.Message);
            }
        }

        // Фонт өөрчлөх
        private void ChangeFont()
        {
            if (CurrentEditor == null) return;

            FontDialog dialog = new FontDialog();
            dialog.Font = CurrentEditor.SelectionFont ?? CurrentEditor.Font;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                CurrentEditor.SelectionFont = dialog.Font;
                CurrentEditor.Focus();
            }
        }

        // Текст хайх
        private void FindText()
        {
            if (CurrentEditor == null) return;

            string search = ShowInput("Хайх үгээ оруулна уу:", "Хайлт");

            if (string.IsNullOrEmpty(search)) return;

            int index = CurrentEditor.Find(
                search,
                CurrentEditor.SelectionStart + CurrentEditor.SelectionLength,
                RichTextBoxFinds.None);

            if (index < 0)
            {
                index = CurrentEditor.Find(search);
            }

            if (index >= 0)
            {
                CurrentEditor.Focus();
            }
            else
            {
                MessageBox.Show("Хайсан текст олдсонгүй.");
            }
        }

        private string ShowInput(string message, string title)
        {
            Form prompt = new Form();
            prompt.Width = 350;
            prompt.Height = 150;
            prompt.Text = title;
            prompt.StartPosition = FormStartPosition.CenterParent;
            prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
            prompt.MaximizeBox = false;
            prompt.MinimizeBox = false;

            Label label = new Label();
            label.Text = message;
            label.SetBounds(15, 15, 300, 25);

            TextBox input = new TextBox();
            input.SetBounds(15, 45, 300, 25);

            Button ok = new Button();
            ok.Text = "Хайх";
            ok.DialogResult = DialogResult.OK;
            ok.SetBounds(230, 80, 85, 28);

            prompt.Controls.AddRange(new Control[] { label, input, ok });
            prompt.AcceptButton = ok;

            return prompt.ShowDialog(this) == DialogResult.OK
                ? input.Text : "";
        }

        // Үг мөр шилжүүлэх
        private void ToggleWordWrap()
        {
            if (CurrentEditor != null)
                CurrentEditor.WordWrap = !CurrentEditor.WordWrap;
        }

        // About цонх
        private void ShowAbout()
        {
            Form about = new Form();

            about.Text = "About";
            about.Size = new Size(450, 370);
            about.StartPosition = FormStartPosition.CenterParent;
            about.FormBorderStyle = FormBorderStyle.FixedDialog;
            about.MaximizeBox = false;
            about.MinimizeBox = false;
            about.BackColor = Color.Teal;

            Label info = new Label();
            info.Dock = DockStyle.Fill;
            info.Padding = new Padding(25);
            info.ForeColor = Color.White;
            info.Font = new Font("Arial", 14);
            info.Text =
                "Тэмдэглэлийн дэвтэр\n\n" +
                "Version 1.0\n\n" +
                "Copyright : © 2026 МУБИС\n\n" +
                "All rights reserved\n\n" +
                "Оюутан: А.Нурали\n\n" +
                "Оюутны код: M.SW24D040";

            Button ok = new Button();
            ok.Text = "OK";
            ok.Size = new Size(80, 30);
            ok.Dock = DockStyle.Bottom;
            ok.Click += (s, e) => about.Close();

            about.Controls.Add(info);
            about.Controls.Add(ok);

            about.ShowDialog(this);
        }

        // Хэвлэх
        private void PrintText()
        {
            if (CurrentEditor == null) return;

            string text = CurrentEditor.Text;

            printDocument.PrintPage += (s, e) =>
            {
                e.Graphics.DrawString(
                    text,
                    CurrentEditor.Font,
                    Brushes.Black,
                    e.MarginBounds);
            };

            PrintDialog dialog = new PrintDialog();
            dialog.Document = printDocument;

            if (dialog.ShowDialog() == DialogResult.OK)
                printDocument.Print();

            printDocument.PrintPage -= (s, e) => { };
        }

        // Мөр, багана харуулах
        private void UpdateStatus()
        {
            if (CurrentEditor == null)
            {
                lblLine.Text = "Line: 1";
                lblColumn.Text = "Багана: 1";
                return;
            }

            int position = CurrentEditor.SelectionStart;
            int line = CurrentEditor.GetLineFromCharIndex(position) + 1;
            int column = position -
                CurrentEditor.GetFirstCharIndexOfCurrentLine() + 1;

            lblLine.Text = "Line: " + line;
            lblColumn.Text = "Багана: " + column;
            lblReady.Text = "Ready";
        }
    }
}
