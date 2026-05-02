using System.Drawing;
using System.Windows.Forms;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Services;

namespace SmartExpenseTracker.Forms
{
    public class ProfileForm : Form
    {
        private readonly AuthService _auth = new AuthService();
        private TextBox txtFullName, txtCurrentPass, txtNewPass, txtConfirmPass;
        private Label lblInfo;

        public ProfileForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "My Profile";
            this.Size = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = ThemeManager.Background;

            var lblTitle = new Label
            {
                Text = "👤 My Profile",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 99, 255),
                AutoSize = true,
                Location = new Point(30, 20)
            };

            var lblUser = new Label
            {
                Text = $"Username: {UserSession.Username}    Role: {UserSession.Role}",
                Font = new Font("Segoe UI", 9),
                ForeColor = ThemeManager.SubText,
                AutoSize = true,
                Location = new Point(30, 58)
            };

            MakeLabel("Full Name", 90);
            txtFullName = MakeTxt(112);
            txtFullName.Text = UserSession.FullName;

            MakeLabel("Current Password", 155);
            txtCurrentPass = MakeTxt(177);
            txtCurrentPass.UseSystemPasswordChar = true;

            MakeLabel("New Password", 220);
            txtNewPass = MakeTxt(242);
            txtNewPass.UseSystemPasswordChar = true;

            MakeLabel("Confirm New Password", 285);
            txtConfirmPass = MakeTxt(307);
            txtConfirmPass.UseSystemPasswordChar = true;

            lblInfo = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(108, 99, 255),
                AutoSize = true,
                Location = new Point(30, 345)
            };

            var btnSave = new Button
            {
                Text = "Save Changes",
                Location = new Point(30, 360),
                Size = new Size(340, 38),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                lblInfo.Text = "Profile update: Re-implement with UserRepository as needed.";
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblUser, txtFullName, txtCurrentPass, txtNewPass, txtConfirmPass, lblInfo, btnSave
            });
        }

        private void MakeLabel(string text, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(30, y)
            });
        }

        private TextBox MakeTxt(int y) => new TextBox
        {
            Location = new Point(30, y),
            Size = new Size(340, 28),
            BackColor = ThemeManager.Surface,
            ForeColor = ThemeManager.TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10)
        };
    }
}
