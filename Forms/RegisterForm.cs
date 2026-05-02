using System;
using System.Drawing;
using System.Windows.Forms;
using SmartExpenseTracker.Services;

namespace SmartExpenseTracker.Forms
{
    public class RegisterForm : Form
    {
        private readonly AuthService _auth = new AuthService();
        private TextBox txtFullName, txtUsername, txtPassword, txtConfirm;
        private Label lblError;
        private Button btnRegister;

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense - Register";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Helpers.ThemeManager.Background;

            var lblTitle = new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 99, 255),
                AutoSize = true,
                Location = new Point(40, 30)
            };

            AddField("Full Name", 90, out var lblN, out txtFullName);
            AddField("Username", 160, out var lblU, out txtUsername);
            AddField("Password", 230, out var lblP, out txtPassword);
            txtPassword.UseSystemPasswordChar = true;
            AddField("Confirm Password", 300, out var lblC, out txtConfirm);
            txtConfirm.UseSystemPasswordChar = true;

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(220, 60, 60),
                Font = new Font("Segoe UI", 9),
                AutoSize = false,
                Size = new Size(360, 20),
                Location = new Point(40, 370)
            };

            btnRegister = new Button
            {
                Text = "Create Account",
                Location = new Point(40, 395),
                Size = new Size(360, 42),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblN, txtFullName, lblU, txtUsername,
                lblP, txtPassword, lblC, txtConfirm, lblError, btnRegister
            });

            this.AcceptButton = btnRegister;
        }

        private void AddField(string label, int y, out Label lbl, out TextBox txt)
        {
            lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Helpers.ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(40, y)
            };
            txt = new TextBox
            {
                Location = new Point(40, y + 20),
                Size = new Size(360, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Helpers.ThemeManager.Surface,
                ForeColor = Helpers.ThemeManager.TextColor,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirm.Text)
            {
                lblError.Text = "Passwords do not match.";
                return;
            }

            var (success, error) = _auth.Register(
                txtUsername.Text.Trim(),
                txtPassword.Text,
                txtFullName.Text.Trim()
            );

            if (success)
            {
                MessageBox.Show("Account created! You can now log in.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                lblError.Text = error;
            }
        }
    }
}
