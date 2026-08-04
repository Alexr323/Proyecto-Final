using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Babelz.Forms
{
    public partial class OverlayForm : Form
    {
        public OverlayForm()
        {
            InitializeComponent();

            this.KeyPreview = true;

            PositionOverlay();
        }
        private void OverlayForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Hide();
            }
        }

        private void OverlayForm_Load(object sender, EventArgs e)
        {
            PositionOverlay();
        }

        private void PositionOverlay()
        {
            Rectangle area = Screen.PrimaryScreen.WorkingArea;

            int x = area.Left + (area.Width - this.Width) / 2;
            int y = area.Bottom - this.Height - 40;

            this.Location = new Point(x, y);
        }

        private void richTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void Traslatebutton_Click(object sender, EventArgs e)
        {

        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
