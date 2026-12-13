using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace memocho
{
    public partial class Form1 : Form
    {
        private readonly string memoFilePath = Path.Combine(AppContext.BaseDirectory, "memos.json");
        private string? currentTextFilePath;

        public Form1()
        {
            InitializeComponent();
            FormClosing += Form1_FormClosing;

            lineNumberPanel.Font = memoContent.Font;
            lineNumberPanel.Paint += LineNumberPanel_Paint;
            memoContent.TextChanged += (_, _) => UpdateLineNumbers();
            memoContent.Scroll += (_, _) => UpdateLineNumbers();
            memoContent.FontChanged += (_, _) =>
            {
                lineNumberPanel.Font = memoContent.Font;
                UpdateLineNumbers();
            };
            memoContent.SizeChanged += (_, _) => UpdateLineNumbers();
            UpdateLineNumbers();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!File.Exists(memoFilePath))
            {
                return;
            }

            try
            {
                var savedJson = File.ReadAllText(memoFilePath);
                var savedMemos = JsonSerializer.Deserialize<List<Memo>>(savedJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (savedMemos is { Count: > 0 })
                {
                    title.Text = savedMemos[0].Title;
                    memoContent.Text = savedMemos[0].Content;
                    memoContent.ClearHistory();
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"メモを読み込めませんでした。{Environment.NewLine}{ex.Message}", "読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"メモを読み込めませんでした。{Environment.NewLine}{ex.Message}", "読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                MessageBox.Show(this, $"JSONの形式が正しくありません。{Environment.NewLine}{ex.Message}", "読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateLineNumbers()
        {
            if (lineNumberPanel is not null)
            {
                lineNumberPanel.Invalidate();
            }
        }

        private void LineNumberPanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.Clear(lineNumberPanel.BackColor);

            var lineHeight = memoContent.Font.Height;
            if (lineHeight <= 0)
            {
                lineHeight = 1;
            }

            var firstVisibleLine = memoContent.GetFirstVisibleLine();
            var lineCount = memoContent.Lines.Length;
            var visibleCount = (lineNumberPanel.Height / lineHeight) + 2;

            using var textFormat = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };

            for (var i = 0; i < visibleCount; i++)
            {
                var lineNumber = firstVisibleLine + i + 1;
                if (lineNumber > lineCount)
                {
                    break;
                }

                var bounds = new Rectangle(0, i * lineHeight, lineNumberPanel.Width - 4, lineHeight);
                TextRenderer.DrawText(e.Graphics, lineNumber.ToString(), memoContent.Font, bounds, Color.Gray,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            using var dividerPen = new Pen(Color.FromArgb(220, 220, 220));
            e.Graphics.DrawLine(dividerPen, lineNumberPanel.Width - 1, 0, lineNumberPanel.Width - 1, lineNumberPanel.Height);
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            var memos = new List<Memo>
            {
                new Memo
                {
                    Title = title.Text,
                    Content = memoContent.Text
                }
            };

            try
            {
                var json = JsonSerializer.Serialize(memos);
                File.WriteAllText(memoFilePath, json);
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"メモを保存できませんでした。{Environment.NewLine}{ex.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"メモを保存できませんでした。{Environment.NewLine}{ex.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void undoButton_Click(object sender, EventArgs e)
        {
            memoContent.UndoText();
        }

        private void 開くToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "テキストファイル (*.txt)|*.txt|すべてのファイル (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ウィンドウタイトルを更新
                    this.Text = $"メモ帳 - {Path.GetFileName(openFileDialog1.FileName)}";

                    var content = File.ReadAllText(openFileDialog1.FileName);
                    memoContent.Text = content;
                    memoContent.ClearHistory();
                    title.Text = Path.GetFileNameWithoutExtension(openFileDialog1.FileName);
                    currentTextFilePath = openFileDialog1.FileName;
                }
                catch (IOException ex)
                {
                    MessageBox.Show(this, $"ファイルを開けませんでした。{Environment.NewLine}{ex.Message}", "読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show(this, $"ファイルを開けませんでした。{Environment.NewLine}{ex.Message}", "読み込みエラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void 名前を付けて保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "テキストファイル (*.txt)|*.txt|すべてのファイル (*.*)|*.*";
            saveFileDialog1.FileName = currentTextFilePath is null
                ? string.Empty
                : Path.GetFileName(currentTextFilePath);

            if (saveFileDialog1.ShowDialog() == DialogResult.OK && SaveDocument(saveFileDialog1.FileName))
            {
                currentTextFilePath = saveFileDialog1.FileName;
            }
        }

        private void 上書き保存ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentTextFilePath is null)
            {
                名前を付けて保存ToolStripMenuItem_Click(sender, e);
                return;
            }

            SaveDocument(currentTextFilePath);
        }

        private bool SaveDocument(string filePath)
        {
            try
            {
                File.WriteAllText(filePath, memoContent.Text);
                Text = $"メモ帳 - {Path.GetFileName(filePath)}";
                return true;
            }
            catch (IOException ex)
            {
                MessageBox.Show(this, $"ファイルを保存できませんでした。{Environment.NewLine}{ex.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, $"ファイルを保存できませんでした。{Environment.NewLine}{ex.Message}", "保存エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        private void 終了ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // アプリケーションを終了する
            Application.Exit();
        }

        private void フォントToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = memoContent.Font;
            fontDialog1.ShowColor = false;
            fontDialog1.ShowEffects = false;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                memoContent.Font = fontDialog1.Font;
            }
        }

        private void 背景色ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = memoContent.BackColor;

            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                memoContent.BackColor = colorDialog1.Color;
            }
        }

        private void memoContent_TextChanged(object sender, EventArgs e)
        {
            var contentLength = memoContent.Text.Length;
            textLength.Text = $"文字数: {contentLength}";
        }

        private void redoButton_Click(object sender, EventArgs e)
        {
            memoContent.RedoText();
        }
    }

    public class LineNumberTextBox : TextBox
    {
        private const int EmGetFirstVisibleLine = 0xCE;
        private const int WmVScroll = 0x115;
        private const int WmMouseWheel = 0x20A;
        private readonly Stack<string> undoHistory = new();
        private readonly Stack<string> redoHistory = new();
        private string previousText = string.Empty;
        private bool restoringHistory;

        public LineNumberTextBox()
        {
            TextChanged += HandleTextChanged;
        }

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

        public event EventHandler? Scroll;

        public int GetFirstVisibleLine()
        {
            return IsHandleCreated ? SendMessage(Handle, EmGetFirstVisibleLine, IntPtr.Zero, IntPtr.Zero) : 0;
        }

        public void UndoText()
        {
            if (undoHistory.Count == 0)
            {
                return;
            }

            redoHistory.Push(Text);
            RestoreText(undoHistory.Pop());
        }

        public void RedoText()
        {
            if (redoHistory.Count == 0)
            {
                return;
            }

            undoHistory.Push(Text);
            RestoreText(redoHistory.Pop());
        }

        public void ClearHistory()
        {
            undoHistory.Clear();
            redoHistory.Clear();
            previousText = Text;
        }

        private void HandleTextChanged(object? sender, EventArgs e)
        {
            if (restoringHistory)
            {
                return;
            }

            undoHistory.Push(previousText);
            previousText = Text;
            redoHistory.Clear();
        }

        private void RestoreText(string text)
        {
            restoringHistory = true;
            try
            {
                Text = text;
                Select(TextLength, 0);
                previousText = Text;
            }
            finally
            {
                restoringHistory = false;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Z))
            {
                UndoText();
                return true;
            }

            if (keyData == (Keys.Control | Keys.Y))
            {
                RedoText();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg is WmVScroll or WmMouseWheel)
            {
                Scroll?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public class Memo
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
