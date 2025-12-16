namespace Bai8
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
            TitleLabel = new Label();
            DigitalTimeLabel = new Label();
            SuspendLayout();
            // 
            // TitleLabel
            // 
            TitleLabel.Dock = DockStyle.Top;
            TitleLabel.Font = new Font("Segoe UI Black", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.ForeColor = Color.White;
            TitleLabel.Location = new Point(0, 0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(692, 60);
            TitleLabel.TabIndex = 0;
            TitleLabel.Text = "Analog Clock";
            TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DigitalTimeLabel
            // 
            DigitalTimeLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DigitalTimeLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            DigitalTimeLabel.ForeColor = Color.White;
            DigitalTimeLabel.Location = new Point(12, 400);
            DigitalTimeLabel.Name = "DigitalTimeLabel";
            DigitalTimeLabel.Size = new Size(668, 38);
            DigitalTimeLabel.TabIndex = 1;
            DigitalTimeLabel.Text = "00:00:00";
            DigitalTimeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 30);
            ClientSize = new Size(692, 450);
            Controls.Add(DigitalTimeLabel);
            Controls.Add(TitleLabel);
            MinimumSize = new Size(400, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Analog Clock";
            ResumeLayout(false);
        }

        #endregion

        private Label TitleLabel;
        private Label DigitalTimeLabel;
    }
}
