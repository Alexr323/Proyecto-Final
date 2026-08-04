using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Babelz.Services;
using Babelz.Forms;

namespace Babelz
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            overlay = new OverlayForm();

            hotkeyService = new HotkeyService();

            hotkeyService.HotkeyPressed += ShowOverlay;

            hotkeyService.Register();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void TopbarPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MinimizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void CloseButton_Click(object sender, EventArgs e) => this.Close();

        private HotkeyService hotkeyService;
        private OverlayForm overlay;

        private void ShowOverlay(object sender, EventArgs e)
        {
            if (overlay.Visible == false)
            {
                overlay.Show();
            }
            else
            {
                overlay.Hide();
            }
        }
    }
}
