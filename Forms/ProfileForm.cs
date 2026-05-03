using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;

namespace SmartExpenseTracker.Forms
{
    [System.ComponentModel.DesignerCategory("")]
    public class ProfileForm : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();

        private TextBox txtFullName, txtCurrentPass, txtNewPass, txtConfirmPass;
        private Label lblInfo;

        public ProfileForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "My Profile";
            this.Size = new Size(440, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ThemeManager.Background;

            // ── Header ────────────────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(440, 72),
                BackColor = ThemeManager.SidebarBg
            };
            pnlHeader.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Avatar circle
                var av = new Rectangle(24, 16, 40, 40);
                using (var br = new LinearGradientBrush(av, ThemeManager.Accent,
                    Color.FromArgb(255, 101, 132), 135f))
                    g.FillEllipse(br, av);

                string initials = GetInitials(UserSession.FullName);
                var sf = new StringFormat
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using (var br = new SolidBrush(Color.White))
                    g.DrawString(initials, new Font("Segoe UI Semibold", 14), br,
                        new RectangleF(av.X, av.Y, av.Width, av.Height), sf);

                using (var br = new SolidBrush(Color.White))
                    g.DrawString(UserSession.FullName ?? UserSession.Username,
                        new Font("Segoe UI", 11, FontStyle.Bold), br, new PointF(74, 18));
                using (var br = new SolidBrush(Color.FromArgb(120, 120, 180)))
                    g.DrawString($"@{UserSession.Username}  •  {UserSession.Role}",
                        new Font("Segoe UI", 8.5f), br, new PointF(74, 40));
            };

            // ── Section: Personal Info ────────────────────────────────────────
            var lblSec1 = SectionLabel("Personal Information", 90);

            MakeLabel("Full Name", 118);
            txtFullName = MakeTxt(140);
            txtFullName.Text = UserSession.FullName;

            // ── Section: Change Password ──────────────────────────────────────
            var lblSec2 = SectionLabel("Change Password", 188);

            MakeLabel("Current Password", 216);
            txtCurrentPass = MakeTxt(238);
            txtCurrentPass.UseSystemPasswordChar = true;

            MakeLabel("New Password", 272);
            txtNewPass = MakeTxt(294);
            txtNewPass.UseSystemPasswordChar = true;

            MakeLabel("Confirm New Password", 328);
            txtConfirmPass = MakeTxt(350);
            txtConfirmPass.UseSystemPasswordChar = true;

            // ── Feedback label ────────────────────────────────────────────────
            lblInfo = new Label
            {
                Text = "",
                ForeColor = ThemeManager.Success,
                Font = new Font("Segoe UI", 9),
                AutoSize = false,
                Size = new Size(380, 18),
                Location = new Point(30, 396)
            };

            // ── Save button ───────────────────────────────────────────────────
            var btnSave = new Button
            {
                Text = "Save Changes",
                Location = new Point(30, 418),
                Size = new Size(180, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnSave, ThemeManager.BtnStyle.Primary);
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(225, 418),
                Size = new Size(175, 40),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnCancel, ThemeManager.BtnStyle.Neutral);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                pnlHeader, lblSec1, txtFullName,
                lblSec2, txtCurrentPass, txtNewPass, txtConfirmPass,
                lblInfo, btnSave, btnCancel
            });
        }

        // ── Save handler ──────────────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblInfo.ForeColor = ThemeManager.Danger;
            lblInfo.Text = "";

            bool anyChange = false;

            // ── Update full name ──────────────────────────────────────────────
            string newName = txtFullName.Text.Trim();
            if (string.IsNullOrWhiteSpace(newName))
            {
                lblInfo.Text = "Full name cannot be empty."; return;
            }
            if (newName != UserSession.FullName)
            {
                if (!_userRepo.UpdateFullName(UserSession.UserId, newName))
                { lblInfo.Text = "Failed to update name."; return; }

                UserSession.FullName = newName; // update session
                anyChange = true;
            }

            // ── Update password (only if any password field is filled) ─────────
            bool anyPassField = !string.IsNullOrEmpty(txtCurrentPass.Text)
                             || !string.IsNullOrEmpty(txtNewPass.Text)
                             || !string.IsNullOrEmpty(txtConfirmPass.Text);

            if (anyPassField)
            {
                if (string.IsNullOrEmpty(txtCurrentPass.Text))
                { lblInfo.Text = "Enter your current password."; return; }

                if (!_userRepo.VerifyPassword(UserSession.UserId, txtCurrentPass.Text))
                { lblInfo.Text = "Current password is incorrect."; return; }

                if (txtNewPass.Text.Length < 6)
                { lblInfo.Text = "New password must be at least 6 characters."; return; }

                if (txtNewPass.Text != txtConfirmPass.Text)
                { lblInfo.Text = "New passwords do not match."; return; }

                if (!_userRepo.UpdatePassword(UserSession.UserId, txtNewPass.Text))
                { lblInfo.Text = "Failed to update password."; return; }

                // Clear password fields after success
                txtCurrentPass.Clear();
                txtNewPass.Clear();
                txtConfirmPass.Clear();
                anyChange = true;
            }

            if (anyChange)
            {
                lblInfo.ForeColor = ThemeManager.Success;
                lblInfo.Text = "✓ Profile updated successfully!";
                this.Invalidate(); // repaint header with new name
            }
            else
            {
                lblInfo.ForeColor = ThemeManager.SubText;
                lblInfo.Text = "No changes to save.";
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────────
        private Label SectionLabel(string text, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ThemeManager.Accent,
                AutoSize = true,
                Location = new Point(30, y)
            };
            this.Controls.Add(lbl);

            // Underline separator
            var sep = new Panel
            {
                Location = new Point(30, y + 18),
                Size = new Size(380, 1),
                BackColor = ThemeManager.BorderColor
            };
            this.Controls.Add(sep);
            return lbl;
        }

        private void MakeLabel(string text, int y)
        {
            this.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = ThemeManager.SubText,
                AutoSize = true,
                Location = new Point(30, y)
            });
        }

        private TextBox MakeTxt(int y) => new TextBox
        {
            Location = new Point(30, y),
            Size = new Size(380, 28),
            BackColor = ThemeManager.Surface,
            ForeColor = ThemeManager.TextColor,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10)
        };

        private static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var p = name.Trim().Split(' ');
            return p.Length >= 2 ? $"{p[0][0]}{p[p.Length - 1][0]}" : name[0].ToString().ToUpper();
        }
    }
}