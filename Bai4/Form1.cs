using System.Drawing;

namespace Bai4
{
    public partial class Form1 : Form
    {
        private const float DefaultFontSize = 28f;
        private const string DefaultFontName = "Arial";
        private const string DefaultText = "Hello";

        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateFont()
        {
            try
            {
                string fontName = GetSelectedFontName();
                float fontSize = GetSelectedFontSize();
                FontStyle fontStyle = GetFontStyle();
                
                Font newFont = new Font(fontName, fontSize, fontStyle);
                ResultLabel.Font?.Dispose();
                ResultLabel.Font = newFont;
                
                UpdateTextAlignment();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating font: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetSelectedFontName()
        {
            if (FontBox.SelectedItem != null)
            {
                return FontBox.SelectedItem.ToString() ?? DefaultFontName;
            }
            return DefaultFontName;
        }

        private float GetSelectedFontSize()
        {
            if (SizeBox.SelectedItem != null && 
                float.TryParse(SizeBox.SelectedItem.ToString(), out float size))
            {
                return Math.Max(6f, Math.Min(72f, size));
            }
            return DefaultFontSize;
        }

        private FontStyle GetFontStyle()
        {
            FontStyle style = FontStyle.Regular;
            if (BoldChk.Checked) style |= FontStyle.Bold;
            if (ItalicChk.Checked) style |= FontStyle.Italic;
            if (UnderlineChk.Checked) style |= FontStyle.Underline;
            return style;
        }

        private void UpdateTextAlignment()
        {
            if (LeftAlignBtn.Checked)
            {
                ResultLabel.TextAlign = ContentAlignment.MiddleLeft;
            }
            else if (CenterAlignBtn.Checked)
            {
                ResultLabel.TextAlign = ContentAlignment.MiddleCenter;
            }
            else if (RightAlignBtn.Checked)
            {
                ResultLabel.TextAlign = ContentAlignment.MiddleRight;
            }
        }

        private void FontBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void SizeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void BoldChk_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void ItalicChk_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void UnderlineChk_CheckedChanged(object sender, EventArgs e)
        {
            UpdateFont();
        }

        private void ColorBtn_Click(object sender, EventArgs e)
        {
            using (ColorDialog colorDialog = new ColorDialog())
            {
                colorDialog.Color = ResultLabel.ForeColor;
                colorDialog.FullOpen = true;
                
                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    ResultLabel.ForeColor = colorDialog.Color;
                    ColorBtn.BackColor = colorDialog.Color;
                }
            }
        }

        private void LeftAlignBtn_CheckedChanged(object sender, EventArgs e)
        {
            if (LeftAlignBtn.Checked)
            {
                UpdateFont();
            }
        }

        private void CenterAlignBtn_CheckedChanged(object sender, EventArgs e)
        {
            if (CenterAlignBtn.Checked)
            {
                UpdateFont();
            }
        }

        private void RightAlignBtn_CheckedChanged(object sender, EventArgs e)
        {
            if (RightAlignBtn.Checked)
            {
                UpdateFont();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeFonts();
            InitializeSizes();
            InitializeDefaults();
            UpdateFont();
        }

        private void InitializeFonts()
        {
            FontBox.BeginUpdate();
            FontBox.Items.Clear();
            
            foreach (FontFamily fontFamily in FontFamily.Families)
            {
                FontBox.Items.Add(fontFamily.Name);
            }
            
            FontBox.EndUpdate();
            
            int defaultIndex = FontBox.Items.IndexOf(DefaultFontName);
            if (defaultIndex >= 0)
            {
                FontBox.SelectedIndex = defaultIndex;
            }
            else if (FontBox.Items.Count > 0)
            {
                FontBox.SelectedIndex = 0;
            }
        }

        private void InitializeSizes()
        {
            SizeBox.BeginUpdate();
            SizeBox.Items.Clear();
            
            int[] sizes = { 6, 8, 10, 12, 14, 16, 18, 20, 24, 28, 30, 36, 48, 60, 72 };
            foreach (int size in sizes)
            {
                SizeBox.Items.Add(size);
            }
            
            SizeBox.EndUpdate();
            
            int defaultIndex = SizeBox.Items.IndexOf((int)DefaultFontSize);
            if (defaultIndex >= 0)
            {
                SizeBox.SelectedIndex = defaultIndex;
            }
            else if (SizeBox.Items.Count > 0)
            {
                SizeBox.SelectedIndex = SizeBox.Items.Count / 2;
            }
        }

        private void InitializeDefaults()
        {
            ResultLabel.Text = DefaultText;
            ResultLabel.ForeColor = Color.Black;
            ColorBtn.BackColor = Color.Black;
            CenterAlignBtn.Checked = true;
        }
    }
}
