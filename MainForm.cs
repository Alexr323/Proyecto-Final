using System;
using System.Drawing;
using System.Windows.Forms;
using Babelz.Services;
using Babelz.Forms;

namespace Babelz
{
    public partial class MainForm : Form
    {
        private HotkeyService hotkeyService;
        private OverlayForm overlay;

        private ScreenCaptureService screenCaptureService;
        private OCRService ocrService;

        public MainForm()
        {
            InitializeComponent();

            Color azulBabelz =
                Color.FromArgb(0, 41, 85);

            this.BackColor = azulBabelz;
            TopbarPanel.BackColor = azulBabelz;

            MinimizeButton.FlatStyle =
                FlatStyle.Flat;

            MinimizeButton.FlatAppearance.BorderSize = 0;
            MinimizeButton.BackColor = azulBabelz;
            MinimizeButton.ForeColor = Color.White;

            CloseButton.FlatStyle =
                FlatStyle.Flat;

            CloseButton.FlatAppearance.BorderSize = 0;
            CloseButton.BackColor = azulBabelz;
            CloseButton.ForeColor = Color.White;

            // Logo
            PictureBox logo = new PictureBox();

            logo.Image =
                Properties.Resources.Logo;

            logo.SizeMode =
                PictureBoxSizeMode.Zoom;

            logo.BackColor =
                Color.Transparent;

            logo.Size =
                new Size(55, 55);

            logo.Location =
                new Point(20, 10);

            this.Controls.Add(logo);
            logo.BringToFront();

            // Título
            Label title = new Label();

            title.Text = "BABELZ";
            title.ForeColor = Color.White;
            title.BackColor = Color.Transparent;

            title.Font =
                new Font(
                    "Segoe UI",
                    16,
                    FontStyle.Bold);

            title.AutoSize = true;

            title.Location =
                new Point(85, 23);

            this.Controls.Add(title);
            title.BringToFront();

            // Instrucción central
            Label instruction = new Label();

            instruction.Text =
                "Presiona CTRL + SHIFT + T para traducir tu pantalla actual";

            instruction.ForeColor = Color.White;
            instruction.BackColor = Color.Transparent;

            instruction.Font =
                new Font(
                    "Segoe UI",
                    18,
                    FontStyle.Regular);

            instruction.TextAlign =
                ContentAlignment.MiddleCenter;

            instruction.AutoSize = false;

            instruction.Size =
                new Size(
                    this.ClientSize.Width - 100,
                    80);

            instruction.Location =
                new Point(
                    50,
                    (this.ClientSize.Height - 80) / 2);

            this.Controls.Add(instruction);
            instruction.BringToFront();

            // Void pequeño
            Bitmap mascotImage =
                new Bitmap(
                    Properties.Resources.Void);

            mascotImage.MakeTransparent(
                Color.White);

            PictureBox mascot =
                new PictureBox();

            mascot.Image =
                mascotImage;

            mascot.SizeMode =
                PictureBoxSizeMode.Zoom;

            mascot.BackColor =
                azulBabelz;

            mascot.Size =
                new Size(35, 35);

            mascot.Location =
                new Point(
                    this.ClientSize.Width - 50,
                    this.ClientSize.Height - 50);

            this.Controls.Add(mascot);
            mascot.BringToFront();

            // Servicios
            screenCaptureService =
                new ScreenCaptureService();

            ocrService =
                new OCRService();

            // Overlay
            overlay =
                new OverlayForm();

            // Hotkey
            hotkeyService =
                new HotkeyService();

            hotkeyService.HotkeyPressed +=
                ShowOverlay;

            hotkeyService.Register();
        }

        private void MainForm_Load(
            object sender,
            EventArgs e)
        {
        }

        private void TopbarPanel_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void MinimizeButton_Click(
            object sender,
            EventArgs e)
        {
            this.WindowState =
                FormWindowState.Minimized;
        }

        private void CloseButton_Click(
            object sender,
            EventArgs e)
        {
            this.Close();
        }

        private async void ShowOverlay(
            object sender,
            EventArgs e)
        {
            if (overlay.Visible)
            {
                overlay.Hide();
                return;
            }

            overlay.Show();
            overlay.ShowProcessing();

            try
            {
                string imagePath =
                    screenCaptureService.CaptureScreen();

                string text =
                    await ocrService.ExtractText(
                        imagePath);

                overlay.SetText(text);
            }
            catch (Exception ex)
            {
                overlay.Hide();

                MessageBox.Show(
                    "Error al capturar o reconocer el texto:\n\n"
                    + ex.Message,
                    "Babelz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}