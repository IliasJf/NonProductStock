using System;
using System.Drawing;
using System.Windows.Forms;

namespace NonProductStock
{
    /// <summary>
    /// Creates the first administrator (on a new database) or changes a password.
    /// Built in code, so it needs no designer file.
    /// </summary>
    public class PasswordForm : Form
    {
        readonly bool firstRun;
        int nextRow = 1;  // row 0 holds the explanation
        readonly TextBox username = new TextBox();
        readonly TextBox current = new TextBox { UseSystemPasswordChar = true };
        readonly TextBox newPassword = new TextBox { UseSystemPasswordChar = true };
        readonly TextBox confirm = new TextBox { UseSystemPasswordChar = true };

        public PasswordForm(bool firstRun)
        {
            this.firstRun = firstRun;
            Text = firstRun ? "Create the administrator account" : "Change password";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = firstRun;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var layout = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(16) };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));

            var intro = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(420, 0),
                Margin = new Padding(3, 3, 3, 12),
                Text = firstRun
                    ? "This is a new database. Choose the username and password of the first account."
                    : "Enter your current password, then the new one (at least " + Accounts.MinPasswordLength + " characters).",
            };
            layout.Controls.Add(intro, 0, 0);
            layout.SetColumnSpan(intro, 2);

            AddRow(layout, "Username", username);
            if (!firstRun)
                AddRow(layout, "Current password", current);
            AddRow(layout, firstRun ? "Password" : "New password", newPassword);
            AddRow(layout, "Confirm password", confirm);

            var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 12, 0, 0) };
            var save = new Button { Text = firstRun ? "Create account" : "Change password", AutoSize = true };
            var cancel = new Button { Text = "Cancel", AutoSize = true, DialogResult = DialogResult.Cancel };
            save.Click += Save;
            buttons.Controls.Add(save);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, nextRow);
            layout.SetColumnSpan(buttons, 2);

            Controls.Add(layout);
            AcceptButton = save;
            CancelButton = cancel;
        }

        void AddRow(TableLayoutPanel layout, string label, TextBox box)
        {
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 12, 6) }, 0, nextRow);
            box.Dock = DockStyle.Fill;
            layout.Controls.Add(box, 1, nextRow);
            nextRow++;
        }

        void Save(object sender, EventArgs e)
        {
            string name = username.Text.Trim();
            if (name.Length == 0)
            {
                Warn("Enter a username.");
                return;
            }
            if (newPassword.Text.Length < Accounts.MinPasswordLength)
            {
                Warn("The password needs at least " + Accounts.MinPasswordLength + " characters.");
                return;
            }
            if (newPassword.Text != confirm.Text)
            {
                Warn("The two passwords are not the same.");
                return;
            }
            try
            {
                if (firstRun)
                {
                    Accounts.Create(name, newPassword.Text);
                }
                else
                {
                    if (!Accounts.SignIn(name, current.Text))
                    {
                        Warn("Username or current password is incorrect.");
                        return;
                    }
                    Accounts.SetPassword(name, newPassword.Text);
                }
            }
            catch (Exception ex)
            {
                Warn(ex.Message);
                return;
            }
            MessageBox.Show(firstRun ? "Account created. You can sign in now." : "Password changed.", Text,
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        void Warn(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
