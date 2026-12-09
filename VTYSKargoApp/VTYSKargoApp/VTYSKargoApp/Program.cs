using System;
using System.Windows.Forms;

namespace VTYSKargoApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (BaglantiFormu baglantiFormu = new BaglantiFormu())
            {
                if (baglantiFormu.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new AnaForm());
        }
    }
}
