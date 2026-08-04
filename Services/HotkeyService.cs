using NHotkey;
using NHotkey.WindowsForms;
using System;
using System.Windows.Forms;

namespace Babelz.Services
{
    public class HotkeyService
    {
        public event EventHandler HotkeyPressed;


        public void Register()
        {
            HotkeyManager.Current.AddOrReplace(
                "BabelCapture",
                Keys.Control | Keys.Shift | Keys.T,
                OnHotkeyPressed
            );
        }


        private void OnHotkeyPressed(object sender, HotkeyEventArgs e)
        {
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
        }


        public void Unregister()
        {
            HotkeyManager.Current.Remove("BabelCapture");
        }
    }
}   