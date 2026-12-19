using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Vòng lặp Đăng nhập -> FormMainShell -> Đăng xuất quay lại FormLogin
            while (true)
            {
                using (FormLogin loginForm = new FormLogin())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK || !SessionManager.IsLoggedIn)
                    {
                        break;
                    }
                }

                bool logoutRequested = false;
                using (FormMainShell mainShell = new FormMainShell())
                {
                    Application.Run(mainShell);
                    logoutRequested = mainShell.IsLogoutRequested;
                }

                if (!logoutRequested)
                {
                    break;
                }
            }
        }
    }
}
