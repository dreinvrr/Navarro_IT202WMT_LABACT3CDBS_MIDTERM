using System;
using System.Windows.Forms;

namespace Navarro_IT202WMT_LABACT3CDBS_MIDTERM
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LifeDecisionForm());
        }
    }
}