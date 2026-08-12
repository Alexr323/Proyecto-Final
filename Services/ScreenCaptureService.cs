using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Babelz.Services
{
    internal class ScreenCaptureService
    {

        public string CaptureScreen()
        {
            string filePath = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                "babelz_capture.png");

            Rectangle bounds = Screen.PrimaryScreen.Bounds;

            using (Bitmap bitmap = new Bitmap(bounds.Width, bounds.Height))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.CopyFromScreen(
                        bounds.Location,
                        Point.Empty,
                        bounds.Size);
                }

                bitmap.Save(filePath, ImageFormat.Png);
            }

            return filePath;
        }
    }
}
