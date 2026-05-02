using System;
using System.Drawing;
using System.Windows.Forms;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Services;

namespace SmartExpenseTracker.Forms
{
    public class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        // Controls
        private Panel pnlLeft, pnlRight;
        private Label lblTitle, lblSubtitle, lblAppName, lblTagline;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnToggleTheme;
        private LinkLabel lnkRegister;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense Tracker - Login";
            this.Size = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Left panel (branding)
            pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = Color.FromArgb(108, 99, 255)
            };

            lblAppName = new Label
            {
                Text = "💰 SmartExpense",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(340, 50),
                Location = new Point(20, 180),
                TextAlign = ContentAlignment.MiddleCenter
            };
            lblTagline = new Label
            {
                Text = "Track smarter. Spend wiser.\nTake control of your finances.",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(220, 215, 255),
                AutoSize = false,
                Size = new Size(340, 60),
                Location = new Point(20, 240),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlLeft.Controls.Add(lblAppName);
            pnlLeft.Controls.Add(lblTagline);

            // Right panel (form)
            pnlRight = new Panel
            {
                Dock = DockStyle.Fill
            };

            lblTitle = new Label
            {
                Text = "Welcome back",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(60, 80)
            };
            lblSubtitle = new Label
            {
                Text = "Sign in to your account",
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(60, 118)
            };

            var lblUser = new Label { Text = "Username", Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true, Location = new Point(60, 165) };
            txtUsername = new TextBox
            {
                Location = new Point(60, 185),
                Size = new Size(360, 35),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPass = new Label { Text = "Password", Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true, Location = new Point(60, 235) };
            txtPassword = new TextBox
            {
                Location = new Point(60, 255),
                Size = new Size(360, 35),
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(220, 60, 60),
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(60, 300)
            };

            btnLogin = new Button
            {
                Text = "Sign In",
                Location = new Point(60, 325),
                Size = new Size(360, 45),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            lnkRegister = new LinkLabel
            {
                Text = "Don't have an account? Register here",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(100, 385)
            };
            lnkRegister.LinkClicked += (s, e) =>
            {
                new RegisterForm().ShowDialog();
            };

            btnToggleTheme = new Button
            {
                Text = "🌙 Dark Mode",
                Location = new Point(60, 430),
                Size = new Size(360, 35),
                Font = new Font("Segoe UI", 9),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnToggleTheme.Click += (s, e) =>
            {
                ThemeManager.Toggle();
                ApplyTheme();
                btnToggleTheme.Text = ThemeManager.IsDarkMode ? "☀️ Light Mode" : "🌙 Dark Mode";
            };

            pnlRight.Controls.AddRange(new Control[] {
                lblTitle, lblSubtitle, lblUser, txtUsername,
                lblPass, txtPassword, lblError, btnLogin,
                lnkRegister, btnToggleTheme
            });

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);

            // Enter key support
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                lblError.Text = "Please enter username and password.";
                return;
            }

            if (_auth.Login(user, pass))
            {
                this.Hide();
                if (UserSession.IsAdmin)
                    new AdminDashboard().ShowDialog();
                else
                    new ClientDashboard().ShowDialog();

                this.Show();
                txtPassword.Clear();
            }
            else
            {
                lblError.Text = "Invalid credentials or account disabled.";
                txtPassword.Clear();
            }
        }

        private void ApplyTheme()
        {
            pnlRight.BackColor = ThemeManager.Background;
            foreach (Control c in pnlRight.Controls)
            {
                c.ForeColor = ThemeManager.TextColor;
                if (c is TextBox)
                {
                    c.BackColor = ThemeManager.Surface;
                    c.ForeColor = ThemeManager.TextColor;
                }
            }
            lblSubtitle.ForeColor = ThemeManager.SubText;
            this.BackColor = ThemeManager.Background;
        }
    }
}
