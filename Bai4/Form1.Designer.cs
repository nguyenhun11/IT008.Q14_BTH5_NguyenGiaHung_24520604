namespace Bai4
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
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                ResultLabel?.Font?.Dispose();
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
            ResultLabel = new Label();
            SizeLabel = new Label();
            StyleGroupBox = new GroupBox();
            BoldChk = new CheckBox();
            ItalicChk = new CheckBox();
            UnderlineChk = new CheckBox();
            ColorGroupBox = new GroupBox();
            ColorBtn = new Button();
            ColorLabel = new Label();
            AlignGroupBox = new GroupBox();
            LeftAlignBtn = new RadioButton();
            CenterAlignBtn = new RadioButton();
            RightAlignBtn = new RadioButton();
            FontLabel = new Label();
            FontBox = new ComboBox();
            FontGroupBox = new GroupBox();
            SizeBox = new ComboBox();
            StyleGroupBox.SuspendLayout();
            ColorGroupBox.SuspendLayout();
            AlignGroupBox.SuspendLayout();
            FontGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // ResultLabel
            // 
            ResultLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ResultLabel.BackColor = Color.White;
            ResultLabel.BorderStyle = BorderStyle.FixedSingle;
            ResultLabel.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ResultLabel.ForeColor = Color.Black;
            ResultLabel.Location = new Point(20, 164);
            ResultLabel.Name = "ResultLabel";
            ResultLabel.Size = new Size(759, 245);
            ResultLabel.TabIndex = 0;
            ResultLabel.Text = "Hello";
            ResultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SizeLabel
            // 
            SizeLabel.AutoSize = true;
            SizeLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SizeLabel.Location = new Point(19, 72);
            SizeLabel.Name = "SizeLabel";
            SizeLabel.Size = new Size(44, 23);
            SizeLabel.TabIndex = 0;
            SizeLabel.Text = "Size:";
            // 
            // StyleGroupBox
            // 
            StyleGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            StyleGroupBox.Controls.Add(BoldChk);
            StyleGroupBox.Controls.Add(ItalicChk);
            StyleGroupBox.Controls.Add(UnderlineChk);
            StyleGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StyleGroupBox.Location = new Point(367, 20);
            StyleGroupBox.Name = "StyleGroupBox";
            StyleGroupBox.Padding = new Padding(10);
            StyleGroupBox.Size = new Size(240, 62);
            StyleGroupBox.TabIndex = 3;
            StyleGroupBox.TabStop = false;
            StyleGroupBox.Text = "Style";
            // 
            // BoldChk
            // 
            BoldChk.AutoSize = true;
            BoldChk.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BoldChk.Location = new Point(15, 25);
            BoldChk.Name = "BoldChk";
            BoldChk.Size = new Size(51, 36);
            BoldChk.TabIndex = 0;
            BoldChk.Text = "B";
            BoldChk.UseVisualStyleBackColor = true;
            BoldChk.CheckedChanged += BoldChk_CheckedChanged;
            // 
            // ItalicChk
            // 
            ItalicChk.AutoSize = true;
            ItalicChk.Font = new Font("Segoe UI", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            ItalicChk.Location = new Point(72, 26);
            ItalicChk.Name = "ItalicChk";
            ItalicChk.Size = new Size(42, 35);
            ItalicChk.TabIndex = 1;
            ItalicChk.Text = "I";
            ItalicChk.UseVisualStyleBackColor = true;
            ItalicChk.CheckedChanged += ItalicChk_CheckedChanged;
            // 
            // UnderlineChk
            // 
            UnderlineChk.AutoSize = true;
            UnderlineChk.Font = new Font("Segoe UI", 13.8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            UnderlineChk.Location = new Point(120, 26);
            UnderlineChk.Name = "UnderlineChk";
            UnderlineChk.Size = new Size(52, 35);
            UnderlineChk.TabIndex = 2;
            UnderlineChk.Text = "U";
            UnderlineChk.UseVisualStyleBackColor = true;
            UnderlineChk.CheckedChanged += UnderlineChk_CheckedChanged;
            // 
            // ColorGroupBox
            // 
            ColorGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ColorGroupBox.Controls.Add(ColorBtn);
            ColorGroupBox.Controls.Add(ColorLabel);
            ColorGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ColorGroupBox.Location = new Point(367, 88);
            ColorGroupBox.Name = "ColorGroupBox";
            ColorGroupBox.Padding = new Padding(10);
            ColorGroupBox.Size = new Size(240, 61);
            ColorGroupBox.TabIndex = 4;
            ColorGroupBox.TabStop = false;
            ColorGroupBox.Text = "Color";
            // 
            // ColorBtn
            // 
            ColorBtn.BackColor = Color.Black;
            ColorBtn.FlatAppearance.BorderSize = 2;
            ColorBtn.FlatStyle = FlatStyle.Flat;
            ColorBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ColorBtn.Location = new Point(68, 21);
            ColorBtn.Name = "ColorBtn";
            ColorBtn.Size = new Size(159, 30);
            ColorBtn.TabIndex = 1;
            ColorBtn.UseVisualStyleBackColor = false;
            ColorBtn.Click += ColorBtn_Click;
            // 
            // ColorLabel
            // 
            ColorLabel.AutoSize = true;
            ColorLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ColorLabel.Location = new Point(7, 28);
            ColorLabel.Name = "ColorLabel";
            ColorLabel.Size = new Size(55, 23);
            ColorLabel.TabIndex = 0;
            ColorLabel.Text = "Color:";
            // 
            // AlignGroupBox
            // 
            AlignGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            AlignGroupBox.Controls.Add(LeftAlignBtn);
            AlignGroupBox.Controls.Add(CenterAlignBtn);
            AlignGroupBox.Controls.Add(RightAlignBtn);
            AlignGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AlignGroupBox.Location = new Point(613, 20);
            AlignGroupBox.Name = "AlignGroupBox";
            AlignGroupBox.Padding = new Padding(10);
            AlignGroupBox.Size = new Size(166, 129);
            AlignGroupBox.TabIndex = 5;
            AlignGroupBox.TabStop = false;
            AlignGroupBox.Text = "Text Alignment";
            // 
            // LeftAlignBtn
            // 
            LeftAlignBtn.AutoSize = true;
            LeftAlignBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LeftAlignBtn.Location = new Point(13, 25);
            LeftAlignBtn.Name = "LeftAlignBtn";
            LeftAlignBtn.Size = new Size(59, 27);
            LeftAlignBtn.TabIndex = 0;
            LeftAlignBtn.TabStop = true;
            LeftAlignBtn.Text = "Left";
            LeftAlignBtn.UseVisualStyleBackColor = true;
            LeftAlignBtn.CheckedChanged += LeftAlignBtn_CheckedChanged;
            // 
            // CenterAlignBtn
            // 
            CenterAlignBtn.AutoSize = true;
            CenterAlignBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CenterAlignBtn.Location = new Point(13, 58);
            CenterAlignBtn.Name = "CenterAlignBtn";
            CenterAlignBtn.Size = new Size(82, 27);
            CenterAlignBtn.TabIndex = 1;
            CenterAlignBtn.TabStop = true;
            CenterAlignBtn.Text = "Center";
            CenterAlignBtn.UseVisualStyleBackColor = true;
            CenterAlignBtn.CheckedChanged += CenterAlignBtn_CheckedChanged;
            // 
            // RightAlignBtn
            // 
            RightAlignBtn.AutoSize = true;
            RightAlignBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RightAlignBtn.Location = new Point(13, 91);
            RightAlignBtn.Name = "RightAlignBtn";
            RightAlignBtn.Size = new Size(71, 27);
            RightAlignBtn.TabIndex = 2;
            RightAlignBtn.TabStop = true;
            RightAlignBtn.Text = "Right";
            RightAlignBtn.UseVisualStyleBackColor = true;
            RightAlignBtn.CheckedChanged += RightAlignBtn_CheckedChanged;
            // 
            // FontLabel
            // 
            FontLabel.AutoSize = true;
            FontLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FontLabel.Location = new Point(19, 38);
            FontLabel.Name = "FontLabel";
            FontLabel.Size = new Size(48, 23);
            FontLabel.TabIndex = 0;
            FontLabel.Text = "Font:";
            // 
            // FontBox
            // 
            FontBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FontBox.DropDownStyle = ComboBoxStyle.DropDownList;
            FontBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FontBox.FormattingEnabled = true;
            FontBox.Location = new Point(80, 35);
            FontBox.Name = "FontBox";
            FontBox.Size = new Size(231, 31);
            FontBox.TabIndex = 1;
            FontBox.SelectedIndexChanged += FontBox_SelectedIndexChanged;
            // 
            // FontGroupBox
            // 
            FontGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            FontGroupBox.Controls.Add(SizeBox);
            FontGroupBox.Controls.Add(FontBox);
            FontGroupBox.Controls.Add(SizeLabel);
            FontGroupBox.Controls.Add(FontLabel);
            FontGroupBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FontGroupBox.Location = new Point(20, 20);
            FontGroupBox.Name = "FontGroupBox";
            FontGroupBox.Padding = new Padding(10);
            FontGroupBox.Size = new Size(337, 129);
            FontGroupBox.TabIndex = 1;
            FontGroupBox.TabStop = false;
            FontGroupBox.Text = "Font";
            // 
            // SizeBox
            // 
            SizeBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            SizeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            SizeBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SizeBox.FormattingEnabled = true;
            SizeBox.Location = new Point(80, 72);
            SizeBox.Name = "SizeBox";
            SizeBox.Size = new Size(231, 31);
            SizeBox.TabIndex = 1;
            SizeBox.SelectedIndexChanged += SizeBox_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 250);
            ClientSize = new Size(802, 429);
            Controls.Add(AlignGroupBox);
            Controls.Add(ColorGroupBox);
            Controls.Add(StyleGroupBox);
            Controls.Add(FontGroupBox);
            Controls.Add(ResultLabel);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MinimumSize = new Size(820, 460);
            Name = "Form1";
            Padding = new Padding(20);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Font Editor";
            Load += Form1_Load;
            StyleGroupBox.ResumeLayout(false);
            StyleGroupBox.PerformLayout();
            ColorGroupBox.ResumeLayout(false);
            ColorGroupBox.PerformLayout();
            AlignGroupBox.ResumeLayout(false);
            AlignGroupBox.PerformLayout();
            FontGroupBox.ResumeLayout(false);
            FontGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label ResultLabel;
        private Label SizeLabel;
        private GroupBox StyleGroupBox;
        private CheckBox BoldChk;
        private CheckBox ItalicChk;
        private CheckBox UnderlineChk;
        private GroupBox ColorGroupBox;
        private Button ColorBtn;
        private Label ColorLabel;
        private GroupBox AlignGroupBox;
        private RadioButton LeftAlignBtn;
        private RadioButton CenterAlignBtn;
        private RadioButton RightAlignBtn;
        private Label FontLabel;
        private ComboBox FontBox;
        private GroupBox FontGroupBox;
        private ComboBox SizeBox;
    }
}
