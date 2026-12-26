using System;
using System.Windows.Forms;

namespace RenkTuzagi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanını ve tabloları oluşturur.
            Veritabani.VeritabaniOlustur();

            // Giriş formunu açar.
            Application.Run(new GirisForm());
        }
    }
}