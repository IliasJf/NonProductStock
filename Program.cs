using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NonProductStock
{
    static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // A new database has no account yet: create the first one, with a password of your choice.
                if (!Accounts.Any())
                {
                    using (var setup = new PasswordForm(true))
                    {
                        if (setup.ShowDialog() != DialogResult.OK)
                            return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the NonProductManager database.\n\n" + ex.Message +
                                "\n\nCreate it with NP_Manager.sql (see README.md).", "NonProductStock",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new Login());
        }
    }
}
