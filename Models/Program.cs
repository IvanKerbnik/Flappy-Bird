using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Flappy_Bird.Forms;

namespace Flappy_Bird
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
            
            Application.ThreadException += (s,e) =>
                MessageBox.Show($"Ошибка: {e.Exception.Message}");
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                MessageBox.Show($"Критическая ошибка: {e.ExceptionObject}");
            Application.Run(new MainForm());
        }
    }
}
