using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (LoginForm login = new LoginForm())
            {
                // إذا كانت النتيجة OK فافتح MainForm، وإلا لا تفعل شيئاً
                if (login.ShowDialog() ==DialogResult .OK)
                {
                    Application.Run(new MainForm());
                }
            }
        }
    }
}