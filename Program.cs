using System;
using System.Windows.Forms;

namespace StrazcaPredplatnych
{
    internal static class Program
    {
        // Tu sa celý program spúšťa.
        [STAThread]
        static void Main()
        {
            // Aby tlačidlá a ostatné prvky vyzerali moderne, ako vo Windows.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Otvorí hlavné okno. Kým ho nezavriem, program beží.
            Application.Run(new HlavneOkno());
        }
    }
}
