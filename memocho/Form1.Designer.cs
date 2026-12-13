namespace memocho
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            memoContent = new LineNumberTextBox();
            lineNumberPanel = new Panel();
            menuStrip1 = new MenuStrip();
            ファイルToolStripMenuItem = new ToolStripMenuItem();
            開くToolStripMenuItem = new ToolStripMenuItem();
            上書き保存ToolStripMenuItem = new ToolStripMenuItem();
            名前を付けて保存ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            終了ToolStripMenuItem = new ToolStripMenuItem();
            書式ToolStripMenuItem = new ToolStripMenuItem();
            フォントToolStripMenuItem = new ToolStripMenuItem();
            背景色ToolStripMenuItem = new ToolStripMenuItem();
            title = new TextBox();
            label1 = new Label();
            statusStrip1 = new StatusStrip();
            textLength = new ToolStripStatusLabel();
            undoButton = new Button();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            fontDialog1 = new FontDialog();
            colorDialog1 = new ColorDialog();
            redoButton = new Button();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // memoContent
            // 
            memoContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            memoContent.Font = new Font("メイリオ", 9F, FontStyle.Regular, GraphicsUnit.Point, 128);
            memoContent.Location = new Point(50, 87);
            memoContent.Multiline = true;
            memoContent.Name = "memoContent";
            memoContent.ScrollBars = ScrollBars.Both;
            memoContent.Size = new Size(738, 341);
            memoContent.TabIndex = 0;
            memoContent.WordWrap = false;
            memoContent.TextChanged += memoContent_TextChanged;
            // 
            // lineNumberPanel
            // 
            lineNumberPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lineNumberPanel.Location = new Point(12, 87);
            lineNumberPanel.Name = "lineNumberPanel";
            lineNumberPanel.Size = new Size(38, 341);
            lineNumberPanel.TabIndex = 4;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ファイルToolStripMenuItem, 書式ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // ファイルToolStripMenuItem
            // 
            ファイルToolStripMenuItem.BackColor = Color.Cyan;
            ファイルToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 開くToolStripMenuItem, 上書き保存ToolStripMenuItem, 名前を付けて保存ToolStripMenuItem, toolStripMenuItem2, 終了ToolStripMenuItem });
            ファイルToolStripMenuItem.Name = "ファイルToolStripMenuItem";
            ファイルToolStripMenuItem.Size = new Size(53, 20);
            ファイルToolStripMenuItem.Text = "ファイル";
            // 
            // 開くToolStripMenuItem
            // 
            開くToolStripMenuItem.Name = "開くToolStripMenuItem";
            開くToolStripMenuItem.Size = new Size(180, 22);
            開くToolStripMenuItem.Text = "開く";
            開くToolStripMenuItem.Click += 開くToolStripMenuItem_Click;
            // 
            // 上書き保存ToolStripMenuItem
            // 
            上書き保存ToolStripMenuItem.Name = "上書き保存ToolStripMenuItem";
            上書き保存ToolStripMenuItem.Size = new Size(180, 22);
            上書き保存ToolStripMenuItem.Text = "上書き保存";
            上書き保存ToolStripMenuItem.Click += 上書き保存ToolStripMenuItem_Click;
            // 
            // 名前を付けて保存ToolStripMenuItem
            // 
            名前を付けて保存ToolStripMenuItem.Name = "名前を付けて保存ToolStripMenuItem";
            名前を付けて保存ToolStripMenuItem.Size = new Size(180, 22);
            名前を付けて保存ToolStripMenuItem.Text = "名前を付けて保存";
            名前を付けて保存ToolStripMenuItem.Click += 名前を付けて保存ToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(177, 6);
            // 
            // 終了ToolStripMenuItem
            // 
            終了ToolStripMenuItem.Name = "終了ToolStripMenuItem";
            終了ToolStripMenuItem.Size = new Size(180, 22);
            終了ToolStripMenuItem.Text = "終了";
            終了ToolStripMenuItem.Click += 終了ToolStripMenuItem_Click;
            // 
            // 書式ToolStripMenuItem
            // 
            書式ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { フォントToolStripMenuItem, 背景色ToolStripMenuItem });
            書式ToolStripMenuItem.Name = "書式ToolStripMenuItem";
            書式ToolStripMenuItem.Size = new Size(43, 20);
            書式ToolStripMenuItem.Text = "書式";
            // 
            // フォントToolStripMenuItem
            // 
            フォントToolStripMenuItem.Name = "フォントToolStripMenuItem";
            フォントToolStripMenuItem.Size = new Size(110, 22);
            フォントToolStripMenuItem.Text = "フォント";
            フォントToolStripMenuItem.Click += フォントToolStripMenuItem_Click;
            // 
            // 背景色ToolStripMenuItem
            // 
            背景色ToolStripMenuItem.Name = "背景色ToolStripMenuItem";
            背景色ToolStripMenuItem.Size = new Size(110, 22);
            背景色ToolStripMenuItem.Text = "背景色";
            背景色ToolStripMenuItem.Click += 背景色ToolStripMenuItem_Click;
            // 
            // title
            // 
            title.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            title.Font = new Font("メイリオ", 9F, FontStyle.Bold, GraphicsUnit.Point, 128);
            title.Location = new Point(61, 56);
            title.Name = "title";
            title.Size = new Size(727, 25);
            title.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 60);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 3;
            label1.Text = "タイトル";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { textLength });
            statusStrip1.Location = new Point(0, 428);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 7;
            statusStrip1.Text = "statusStrip1";
            // 
            // textLength
            // 
            textLength.Name = "textLength";
            textLength.Size = new Size(118, 17);
            textLength.Text = "toolStripStatusLabel1";
            // 
            // undoButton
            // 
            undoButton.Location = new Point(12, 27);
            undoButton.Name = "undoButton";
            undoButton.Size = new Size(38, 23);
            undoButton.TabIndex = 8;
            undoButton.Text = "<";
            toolTip1.SetToolTip(undoButton, "元に戻す");
            undoButton.UseVisualStyleBackColor = true;
            undoButton.Click += undoButton_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // redoButton
            // 
            redoButton.Location = new Point(56, 27);
            redoButton.Name = "redoButton";
            redoButton.Size = new Size(37, 23);
            redoButton.TabIndex = 9;
            redoButton.Text = ">";
            toolTip2.SetToolTip(redoButton, "やり直し");
            redoButton.UseVisualStyleBackColor = true;
            redoButton.Click += redoButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(redoButton);
            Controls.Add(undoButton);
            Controls.Add(statusStrip1);
            Controls.Add(label1);
            Controls.Add(title);
            Controls.Add(lineNumberPanel);
            Controls.Add(memoContent);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "メモ帳";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LineNumberTextBox memoContent;
        private Panel lineNumberPanel;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem ファイルToolStripMenuItem;
        private ToolStripMenuItem 開くToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem 終了ToolStripMenuItem;
        private ToolStripMenuItem 書式ToolStripMenuItem;
        private ToolStripMenuItem フォントToolStripMenuItem;
        private TextBox title;
        private Label label1;
        private Button redoButton;
        private StatusStrip statusStrip1;
        private Button undoButton;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private FontDialog fontDialog1;
        private ToolStripMenuItem 上書き保存ToolStripMenuItem;
        private ToolStripMenuItem 名前を付けて保存ToolStripMenuItem;
        private ToolStripMenuItem 背景色ToolStripMenuItem;
        private ColorDialog colorDialog1;
        private ToolStripStatusLabel textLength;
        private ToolTip toolTip1;
        private ToolTip toolTip2;
    }
}
