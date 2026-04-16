using System;
using System.Windows.Forms;
namespace Question3 {
    static class Program {
        [STAThread] static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new ShoppingForm());
        }
    }
}