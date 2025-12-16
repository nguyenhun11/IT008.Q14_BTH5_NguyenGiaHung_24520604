namespace Bai10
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
            panel1 = new Panel();
            ColorPreview = new Panel();
            ColorBtn = new Button();
            ClearBtn = new Button();
            SampleBtn = new Button();
            FreeDrawBtn = new Button();
            EndCapCb = new ComboBox();
            StartCapCb = new ComboBox();
            DashCapCb = new ComboBox();
            LineJoinCb = new ComboBox();
            WidthCb = new ComboBox();
            DashStyleCb = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            DrawPanel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 245, 250);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(ColorPreview);
            panel1.Controls.Add(ColorBtn);
            panel1.Controls.Add(ClearBtn);
            panel1.Controls.Add(SampleBtn);
            panel1.Controls.Add(FreeDrawBtn);
            panel1.Controls.Add(EndCapCb);
            panel1.Controls.Add(StartCapCb);
            panel1.Controls.Add(DashCapCb);
            panel1.Controls.Add(LineJoinCb);
            panel1.Controls.Add(WidthCb);
            panel1.Controls.Add(DashStyleCb);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(320, 600);
            panel1.TabIndex = 0;
            // 
            // ColorPreview
            // 
            ColorPreview.BackColor = Color.Red;
            ColorPreview.BorderStyle = BorderStyle.FixedSingle;
            ColorPreview.Location = new Point(128, 400);
            ColorPreview.Name = "ColorPreview";
            ColorPreview.Size = new Size(60, 30);
            ColorPreview.TabIndex = 15;
            // 
            // ColorBtn
            // 
            ColorBtn.BackColor = Color.FromArgb(70, 130, 180);
            ColorBtn.FlatStyle = FlatStyle.Flat;
            ColorBtn.ForeColor = Color.White;
            ColorBtn.Location = new Point(200, 400);
            ColorBtn.Name = "ColorBtn";
            ColorBtn.Size = new Size(100, 30);
            ColorBtn.TabIndex = 14;
            ColorBtn.Text = "Choose Color";
            ColorBtn.UseVisualStyleBackColor = false;
            // 
            // ClearBtn
            // 
            ClearBtn.BackColor = Color.FromArgb(220, 53, 69);
            ClearBtn.FlatStyle = FlatStyle.Flat;
            ClearBtn.ForeColor = Color.White;
            ClearBtn.Location = new Point(20, 450);
            ClearBtn.Name = "ClearBtn";
            ClearBtn.Size = new Size(280, 35);
            ClearBtn.TabIndex = 13;
            ClearBtn.Text = "Clear Canvas";
            ClearBtn.UseVisualStyleBackColor = false;
            // 
            // SampleBtn
            // 
            SampleBtn.BackColor = Color.FromArgb(40, 167, 69);
            SampleBtn.FlatStyle = FlatStyle.Flat;
            SampleBtn.ForeColor = Color.White;
            SampleBtn.Location = new Point(160, 500);
            SampleBtn.Name = "SampleBtn";
            SampleBtn.Size = new Size(140, 35);
            SampleBtn.TabIndex = 12;
            SampleBtn.Text = "Sample Shapes";
            SampleBtn.UseVisualStyleBackColor = false;
            // 
            // FreeDrawBtn
            // 
            FreeDrawBtn.BackColor = Color.FromArgb(23, 162, 184);
            FreeDrawBtn.FlatStyle = FlatStyle.Flat;
            FreeDrawBtn.ForeColor = Color.White;
            FreeDrawBtn.Location = new Point(20, 500);
            FreeDrawBtn.Name = "FreeDrawBtn";
            FreeDrawBtn.Size = new Size(130, 35);
            FreeDrawBtn.TabIndex = 11;
            FreeDrawBtn.Text = "Free Draw";
            FreeDrawBtn.UseVisualStyleBackColor = false;
            // 
            // EndCapCb
            // 
            EndCapCb.DropDownStyle = ComboBoxStyle.DropDownList;
            EndCapCb.FormattingEnabled = true;
            EndCapCb.Location = new Point(128, 337);
            EndCapCb.Margin = new Padding(3, 0, 3, 15);
            EndCapCb.Name = "EndCapCb";
            EndCapCb.Size = new Size(172, 28);
            EndCapCb.TabIndex = 10;
            // 
            // StartCapCb
            // 
            StartCapCb.DropDownStyle = ComboBoxStyle.DropDownList;
            StartCapCb.FormattingEnabled = true;
            StartCapCb.Location = new Point(128, 277);
            StartCapCb.Margin = new Padding(3, 0, 3, 15);
            StartCapCb.Name = "StartCapCb";
            StartCapCb.Size = new Size(172, 28);
            StartCapCb.TabIndex = 9;
            // 
            // DashCapCb
            // 
            DashCapCb.DropDownStyle = ComboBoxStyle.DropDownList;
            DashCapCb.FormattingEnabled = true;
            DashCapCb.Location = new Point(128, 217);
            DashCapCb.Margin = new Padding(3, 0, 3, 15);
            DashCapCb.Name = "DashCapCb";
            DashCapCb.Size = new Size(172, 28);
            DashCapCb.TabIndex = 8;
            // 
            // LineJoinCb
            // 
            LineJoinCb.DropDownStyle = ComboBoxStyle.DropDownList;
            LineJoinCb.FormattingEnabled = true;
            LineJoinCb.Location = new Point(128, 157);
            LineJoinCb.Margin = new Padding(3, 0, 3, 15);
            LineJoinCb.Name = "LineJoinCb";
            LineJoinCb.Size = new Size(172, 28);
            LineJoinCb.TabIndex = 7;
            // 
            // WidthCb
            // 
            WidthCb.DropDownStyle = ComboBoxStyle.DropDownList;
            WidthCb.FormattingEnabled = true;
            WidthCb.Location = new Point(128, 97);
            WidthCb.Margin = new Padding(3, 0, 3, 15);
            WidthCb.Name = "WidthCb";
            WidthCb.Size = new Size(172, 28);
            WidthCb.TabIndex = 6;
            // 
            // DashStyleCb
            // 
            DashStyleCb.DropDownStyle = ComboBoxStyle.DropDownList;
            DashStyleCb.FormattingEnabled = true;
            DashStyleCb.Location = new Point(128, 37);
            DashStyleCb.Margin = new Padding(3, 0, 3, 15);
            DashStyleCb.Name = "DashStyleCb";
            DashStyleCb.Size = new Size(172, 28);
            DashStyleCb.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.Location = new Point(25, 405);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 6;
            label7.Text = "Color :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(25, 340);
            label6.Margin = new Padding(3, 0, 15, 15);
            label6.Name = "label6";
            label6.Size = new Size(71, 20);
            label6.TabIndex = 5;
            label6.Text = "End Cap :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(25, 280);
            label5.Margin = new Padding(3, 0, 15, 15);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 4;
            label5.Text = "Start Cap :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(25, 220);
            label4.Margin = new Padding(3, 0, 15, 15);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 3;
            label4.Text = "Dash Cap :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(25, 160);
            label3.Margin = new Padding(3, 0, 15, 15);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 2;
            label3.Text = "Line Join :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(25, 100);
            label2.Margin = new Padding(3, 0, 15, 15);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 1;
            label2.Text = "Width :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(25, 40);
            label1.Margin = new Padding(3, 0, 15, 15);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Dash Style :";
            // 
            // DrawPanel
            // 
            DrawPanel.BackColor = Color.White;
            DrawPanel.Dock = DockStyle.Fill;
            DrawPanel.Location = new Point(320, 0);
            DrawPanel.Name = "DrawPanel";
            DrawPanel.Size = new Size(680, 600);
            DrawPanel.TabIndex = 1;
            DrawPanel.Paint += DrawPanel_Paint;
            DrawPanel.Cursor = Cursors.Cross;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(DrawPanel);
            Controls.Add(panel1);
            MinimumSize = new Size(800, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Advanced Pen Drawing Tool";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel DrawPanel;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label7;
        private ComboBox EndCapCb;
        private ComboBox StartCapCb;
        private ComboBox DashCapCb;
        private ComboBox LineJoinCb;
        private ComboBox WidthCb;
        private ComboBox DashStyleCb;
        private Button FreeDrawBtn;
        private Button SampleBtn;
        private Button ClearBtn;
        private Button ColorBtn;
        private Panel ColorPreview;
    }
}
