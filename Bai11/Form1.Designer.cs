namespace Bai11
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
                CleanupResources();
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
            colorDialog1 = new ColorDialog();
            panel1 = new Panel();
            ClearBtn = new Button();
            ColorPreview = new Panel();
            BrushesBox = new GroupBox();
            rbLinear = new RadioButton();
            rbTexture = new RadioButton();
            rbHatch = new RadioButton();
            rbSolid = new RadioButton();
            PenBox = new GroupBox();
            btnColor = new Button();
            txtWidth = new TextBox();
            label1 = new Label();
            ShapesBox = new GroupBox();
            rbEllipse = new RadioButton();
            rbRect = new RadioButton();
            rbLine = new RadioButton();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            BrushesBox.SuspendLayout();
            PenBox.SuspendLayout();
            ShapesBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 245, 250);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(ClearBtn);
            panel1.Controls.Add(BrushesBox);
            panel1.Controls.Add(PenBox);
            panel1.Controls.Add(ShapesBox);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(280, 600);
            panel1.TabIndex = 2;
            // 
            // ClearBtn
            // 
            ClearBtn.BackColor = Color.FromArgb(220, 53, 69);
            ClearBtn.FlatStyle = FlatStyle.Flat;
            ClearBtn.ForeColor = Color.White;
            ClearBtn.Location = new Point(20, 540);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(240, 40);
            ClearBtn.TabIndex = 6;
            ClearBtn.Text = "Clear Canvas";
            ClearBtn.UseVisualStyleBackColor = false;
            ClearBtn.Click += ClearBtn_Click;
            // 
            // ColorPreview
            // 
            ColorPreview.BackColor = Color.Black;
            ColorPreview.BorderStyle = BorderStyle.FixedSingle;
            ColorPreview.Location = new Point(160, 95);
            ColorPreview.Name = "ColorPreview";
            ColorPreview.Size = new Size(50, 30);
            ColorPreview.TabIndex = 5;
            // 
            // BrushesBox
            // 
            BrushesBox.Controls.Add(rbLinear);
            BrushesBox.Controls.Add(rbTexture);
            BrushesBox.Controls.Add(rbHatch);
            BrushesBox.Controls.Add(rbSolid);
            BrushesBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BrushesBox.ForeColor = Color.FromArgb(70, 130, 180);
            BrushesBox.Location = new Point(20, 320);
            BrushesBox.Name = "BrushesBox";
            BrushesBox.Size = new Size(240, 200);
            BrushesBox.TabIndex = 4;
            BrushesBox.TabStop = false;
            BrushesBox.Text = "Brushes";
            // 
            // rbLinear
            // 
            rbLinear.AutoSize = true;
            rbLinear.ForeColor = Color.Black;
            rbLinear.Location = new Point(8, 137);
            rbLinear.Margin = new Padding(5, 3, 3, 10);
            rbLinear.Name = "rbLinear";
            rbLinear.Size = new Size(163, 24);
            rbLinear.TabIndex = 4;
            rbLinear.TabStop = true;
            rbLinear.Text = "LinearGradientBrush";
            rbLinear.UseVisualStyleBackColor = true;
            // 
            // rbTexture
            // 
            rbTexture.AutoSize = true;
            rbTexture.ForeColor = Color.Black;
            rbTexture.Location = new Point(8, 100);
            rbTexture.Margin = new Padding(5, 3, 3, 10);
            rbTexture.Name = "rbTexture";
            rbTexture.Size = new Size(114, 24);
            rbTexture.TabIndex = 3;
            rbTexture.TabStop = true;
            rbTexture.Text = "TextureBrush";
            rbTexture.UseVisualStyleBackColor = true;
            // 
            // rbHatch
            // 
            rbHatch.AutoSize = true;
            rbHatch.ForeColor = Color.Black;
            rbHatch.Location = new Point(8, 63);
            rbHatch.Margin = new Padding(5, 3, 3, 10);
            rbHatch.Name = "rbHatch";
            rbHatch.Size = new Size(105, 24);
            rbHatch.TabIndex = 2;
            rbHatch.TabStop = true;
            rbHatch.Text = "HatchBrush";
            rbHatch.UseVisualStyleBackColor = true;
            // 
            // rbSolid
            // 
            rbSolid.AutoSize = true;
            rbSolid.ForeColor = Color.Black;
            rbSolid.Location = new Point(8, 26);
            rbSolid.Margin = new Padding(5, 3, 3, 10);
            rbSolid.Name = "rbSolid";
            rbSolid.Size = new Size(100, 24);
            rbSolid.TabIndex = 1;
            rbSolid.TabStop = true;
            rbSolid.Text = "SolidBrush";
            rbSolid.UseVisualStyleBackColor = true;
            // 
            // PenBox
            // 
            PenBox.Controls.Add(btnColor);
            PenBox.Controls.Add(ColorPreview);
            PenBox.Controls.Add(txtWidth);
            PenBox.Controls.Add(label1);
            PenBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            PenBox.ForeColor = Color.FromArgb(70, 130, 180);
            PenBox.Location = new Point(20, 170);
            PenBox.Name = "PenBox";
            PenBox.Size = new Size(240, 130);
            PenBox.TabIndex = 1;
            PenBox.TabStop = false;
            PenBox.Text = "Pen";
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.FromArgb(70, 130, 180);
            btnColor.FlatStyle = FlatStyle.Flat;
            btnColor.ForeColor = Color.White;
            btnColor.Location = new Point(20, 85);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(120, 35);
            btnColor.TabIndex = 4;
            btnColor.Text = "Choose Color";
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // txtWidth
            // 
            txtWidth.ForeColor = Color.Black;
            txtWidth.Location = new Point(78, 23);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(93, 27);
            txtWidth.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(8, 26);
            label1.Margin = new Padding(5, 3, 15, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "Width:";
            // 
            // ShapesBox
            // 
            ShapesBox.Controls.Add(rbEllipse);
            ShapesBox.Controls.Add(rbRect);
            ShapesBox.Controls.Add(rbLine);
            ShapesBox.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            ShapesBox.ForeColor = Color.FromArgb(70, 130, 180);
            ShapesBox.Location = new Point(20, 20);
            ShapesBox.Name = "ShapesBox";
            ShapesBox.Size = new Size(240, 130);
            ShapesBox.TabIndex = 0;
            ShapesBox.TabStop = false;
            ShapesBox.Text = "Shapes";
            // 
            // rbEllipse
            // 
            rbEllipse.AutoSize = true;
            rbEllipse.ForeColor = Color.Black;
            rbEllipse.Location = new Point(8, 86);
            rbEllipse.Margin = new Padding(5, 3, 3, 3);
            rbEllipse.Name = "rbEllipse";
            rbEllipse.Size = new Size(69, 24);
            rbEllipse.TabIndex = 2;
            rbEllipse.TabStop = true;
            rbEllipse.Text = "Elipse";
            rbEllipse.UseVisualStyleBackColor = true;
            // 
            // rbRect
            // 
            rbRect.AutoSize = true;
            rbRect.ForeColor = Color.Black;
            rbRect.Location = new Point(8, 56);
            rbRect.Margin = new Padding(5, 3, 3, 3);
            rbRect.Name = "rbRect";
            rbRect.Size = new Size(96, 24);
            rbRect.TabIndex = 1;
            rbRect.TabStop = true;
            rbRect.Text = "Rectangle";
            rbRect.UseVisualStyleBackColor = true;
            // 
            // rbLine
            // 
            rbLine.AutoSize = true;
            rbLine.ForeColor = Color.Black;
            rbLine.Location = new Point(8, 26);
            rbLine.Margin = new Padding(5, 3, 3, 3);
            rbLine.Name = "rbLine";
            rbLine.Size = new Size(57, 24);
            rbLine.TabIndex = 0;
            rbLine.TabStop = true;
            rbLine.Text = "Line";
            rbLine.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(280, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(720, 600);
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Cursor = Cursors.Cross;
            pictureBox1.Paint += pictureBox1_Paint;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            pictureBox1.Resize += pictureBox1_Resize;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Advanced Drawing Tool with Brushes";
            Load += Form1_Load;
            Resize += Form1_Resize;
            panel1.ResumeLayout(false);
            BrushesBox.ResumeLayout(false);
            BrushesBox.PerformLayout();
            PenBox.ResumeLayout(false);
            PenBox.PerformLayout();
            ShapesBox.ResumeLayout(false);
            ShapesBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private ColorDialog colorDialog1;
        private Panel panel1;
        private GroupBox ShapesBox;
        private PictureBox pictureBox1;
        private GroupBox BrushesBox;
        private GroupBox PenBox;
        private RadioButton rbLinear;
        private RadioButton rbTexture;
        private RadioButton rbHatch;
        private RadioButton rbSolid;
        private RadioButton rbEllipse;
        private RadioButton rbRect;
        private RadioButton rbLine;
        private Button btnColor;
        private TextBox txtWidth;
        private Label label1;
        private Panel ColorPreview;
        private Button ClearBtn;
    }
}
