using System;
using System.Windows.Forms;

namespace ZSCredit_Editor
{
    static class Program
    {
        /// <summary>
        ///     The point of entry for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CreditsEditorMainForm());
        }
    }
}
