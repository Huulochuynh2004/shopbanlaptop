using System;
using System.Threading;
using System.Windows.Forms;

namespace LaptopShop
{
    static class Program
    {
        static Mutex mutex;

        [STAThread]
        static void Main()
        {
            bool isNew;
            mutex = new Mutex(true, "LaptopShop", out isNew);

            if (!isNew)
            {
                MessageBox.Show(
                    "Ứng dụng đang chạy!",
                    "Laptop Shop",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Forms.frmLogin());
        }
    }
}
