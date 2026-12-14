using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NonProductStock
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 30, 30));
            var changePassword = new LinkLabel
            {
                Text = "Change password",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(btnLog.Left, btnLog.Bottom + 6),
                Size = new Size(btnLog.Width, 22),
            };
            changePassword.LinkClicked += (s, e) =>
            {
                using (var form = new PasswordForm(false))
                    form.ShowDialog(this);
            };
            btnLog.Parent.Controls.Add(changePassword);
        }
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateRoundRectRgn
        (
           int nLeftRect,
           int nTopRect,
           int nRightRect,
           int nBottomRect,
           int nWidthEllipse,
           int nHeightEllipse
        );

        private void btnLog_Click(object sender, EventArgs e)
        {
            try
            {
                // Compares against a salted hash; an old plain-text password is upgraded here.
                if (!Accounts.SignIn(txtUSERNAME.Text, txtPASS.Text))
                {
                    txtPASS.Text = "";
                    throw new Exception("Username/Password is incorrect.");
                }
                this.Hide();
                Home h = new Home();
                h.ShowDialog();
                txtUSERNAME.Text = "";
                txtPASS.Text = "";
            }
            catch(Exception err)
            {
                MessageBox.Show(err.Message, "Erreur");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
