using System;
using System.Windows.Forms;

namespace MLImageClassifier
{
    /// <summary>
    /// ML Görüntü Sınıflandırıcı Windows Forms uygulamasının giriş noktası.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
