using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Services;

namespace SmartExpenseTracker.Forms
{
    [System.ComponentModel.DesignerCategory("")]
    public class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        private Panel pnlLeft, pnlRight;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin, btnToggleTheme;
        private LinkLabel lnkRegister;
        private Label lblError;

        // Dot panels (custom painted — no Button border issues)
        private DotPanel _dotPurple, _dotPink, _dotGreen;
        private DotPanel _activeDot;

        private static readonly Color[] AccentColors =
        {
            Color.FromArgb(108, 99,  255),  // Purple
            Color.FromArgb(255, 101, 132),  // Pink
            Color.FromArgb(67,  233, 123),  // Green
        };

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense Tracker";
            this.Size = new Size(920, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = ThemeManager.Background;

            // ── Left branding panel ───────────────────────────────────────────
            pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 390,
                BackColor = Color.Transparent
            };
            pnlLeft.Paint += PnlLeft_Paint;

            // ── Dot panels ────────────────────────────────────────────────────
            _dotPurple = new DotPanel(AccentColors[0]);
            _dotPink = new DotPanel(AccentColors[1]);
            _dotGreen = new DotPanel(AccentColors[2]);

            _dotPurple.Clicked += () => ApplyAccent(_dotPurple, AccentColors[0]);
            _dotPink.Clicked += () => ApplyAccent(_dotPink, AccentColors[1]);
            _dotGreen.Clicked += () => ApplyAccent(_dotGreen, AccentColors[2]);

            var tip = new ToolTip();
            tip.SetToolTip(_dotPurple, "Purple accent");
            tip.SetToolTip(_dotPink, "Pink accent");
            tip.SetToolTip(_dotGreen, "Green accent");

            PositionDots();
            pnlLeft.Resize += (s, e) => PositionDots();

            // Set purple as default active
            _activeDot = _dotPurple;
            _dotPurple.IsActive = true;

            pnlLeft.Controls.AddRange(new Control[] { _dotPurple, _dotPink, _dotGreen });

            // ── Right form panel ──────────────────────────────────────────────
            pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Background };

            var lblTitle = new Label
            {
                Text = "Welcome back",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(60, 90)
            };
            var lblSub = new Label
            {
                Text = "Sign in to your SmartExpense account",
                Font = new Font("Segoe UI", 10),
                ForeColor = ThemeManager.SubText,
                AutoSize = true,
                Location = new Point(60, 130)
            };

            var lblUser = MakeFieldLabel("Username", 175);
            txtUsername = MakeTextBox(198, false);

            var lblPass = MakeFieldLabel("Password", 253);
            txtPassword = MakeTextBox(276, true);

            lblError = new Label
            {
                Text = "",
                ForeColor = ThemeManager.Danger,
                Font = new Font("Segoe UI", 9),
                AutoSize = false,
                Size = new Size(380, 22),
                Location = new Point(60, 328)
            };

            btnLogin = new Button
            {
                Text = "Sign In",
                Location = new Point(60, 355),
                Size = new Size(380, 46),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnLogin, ThemeManager.BtnStyle.Primary);
            btnLogin.Click += BtnLogin_Click;

            lnkRegister = new LinkLabel
            {
                Text = "Don't have an account? Register here",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(118, 415),
                LinkColor = ThemeManager.Accent,
                ActiveLinkColor = ThemeManager.Accent
            };
            lnkRegister.LinkClicked += (s, e) => new RegisterForm().ShowDialog();

            btnToggleTheme = new Button
            {
                Text = ThemeManager.IsDarkMode ? "☀  Light Mode" : "🌙  Dark Mode",
                Location = new Point(60, 450),
                Size = new Size(380, 36),
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnToggleTheme, ThemeManager.BtnStyle.Neutral);
            btnToggleTheme.Click += (s, e) =>
            {
                ThemeManager.Toggle();
                btnToggleTheme.Text = ThemeManager.IsDarkMode ? "☀  Light Mode" : "🌙  Dark Mode";
                RefreshTheme();
            };

            pnlRight.Controls.AddRange(new Control[]
            {
                lblTitle, lblSub, lblUser, txtUsername,
                lblPass, txtPassword, lblError, btnLogin,
                lnkRegister, btnToggleTheme
            });

            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
            this.AcceptButton = btnLogin;
        }

        // ── Position dots centered at bottom of left panel ────────────────────
        private void PositionDots()
        {
            const int dotSize = 30;   // outer size (includes ring)
            const int gap = 16;
            int totalW = dotSize * 3 + gap * 2;
            int startX = (pnlLeft.Width - totalW) / 2;
            int dotY = pnlLeft.Height - 60;

            _dotPurple.SetBounds(startX, dotY, dotSize, dotSize);
            _dotPink.SetBounds(startX + dotSize + gap, dotY, dotSize, dotSize);
            _dotGreen.SetBounds(startX + (dotSize + gap) * 2, dotY, dotSize, dotSize);
        }

        // ── Accent color switcher ─────────────────────────────────────────────
        private void ApplyAccent(DotPanel dot, Color color)
        {
            _activeDot.IsActive = false;
            _activeDot.Invalidate();

            _activeDot = dot;
            dot.IsActive = true;
            dot.Invalidate();

            ThemeManager.SetAccent(color);
            pnlLeft.Invalidate(); // repaint icon box

            // Refresh right panel
            ThemeManager.StyleBtn(btnLogin, ThemeManager.BtnStyle.Primary);
            ThemeManager.StyleBtn(btnToggleTheme, ThemeManager.BtnStyle.Neutral);
            lnkRegister.LinkColor = ThemeManager.Accent;
            lnkRegister.ActiveLinkColor = ThemeManager.Accent;
        }

        // ── Left panel paint ──────────────────────────────────────────────────
        private void PnlLeft_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Gradient background
            using (var br = new LinearGradientBrush(
                new Point(0, 0), new Point(pnlLeft.Width, pnlLeft.Height),
                Color.FromArgb(40, 33, 100), Color.FromArgb(18, 20, 35)))
                g.FillRectangle(br, pnlLeft.ClientRectangle);

            // Icon box — uses current accent
            var iconR = new Rectangle(pnlLeft.Width / 2 - 32, 148, 64, 64);
            using (var br = new SolidBrush(ThemeManager.Accent))
            using (var path = ThemeManager.RoundedRect(iconR, 18))
                g.FillPath(br, path);

            using (var br = new SolidBrush(Color.White))
            using (var f = new Font("Segoe UI", 26))
            {
                var sf = new StringFormat
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("$", f, br,
                    new RectangleF(iconR.X, iconR.Y, iconR.Width, iconR.Height), sf);
            }

            // App name
            using (var br = new SolidBrush(Color.White))
            using (var f = new Font("Segoe UI", 22, FontStyle.Bold))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("SmartExpense", f, br,
                    new RectangleF(0, 226, pnlLeft.Width, 40), sf);
            }

            // Tagline
            using (var br = new SolidBrush(Color.FromArgb(170, 160, 220)))
            using (var f = new Font("Segoe UI", 10.5f))
            {
                var sf = new StringFormat
                { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Track smarter.\nSpend wiser.\nTake control of your finances.",
                    f, br, new RectangleF(20, 276, pnlLeft.Width - 40, 90), sf);
            }

            // Label above dots
            using (var br = new SolidBrush(Color.FromArgb(110, 100, 160)))
            using (var f = new Font("Segoe UI", 8f))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("Choose accent color", f, br,
                    new RectangleF(0, pnlLeft.Height - 80, pnlLeft.Width, 18), sf);
            }
        }

        // ── Field helpers ─────────────────────────────────────────────────────
        private Label MakeFieldLabel(string text, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ThemeManager.SubText,
                AutoSize = true,
                Location = new Point(60, y)
            };
            pnlRight.Controls.Add(lbl);
            return lbl;
        }

        private TextBox MakeTextBox(int y, bool password)
        {
            return new TextBox
            {
                Location = new Point(60, y),
                Size = new Size(380, 36),
                Font = new Font("Segoe UI", 11),
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = password
            };
        }

        private void RefreshTheme()
        {
            pnlRight.BackColor = ThemeManager.Background;
            pnlLeft.Invalidate();
            foreach (Control c in pnlRight.Controls)
            {
                if (c is Label lbl && lbl != lblError)
                    lbl.ForeColor = lbl.Font.Bold ? ThemeManager.TextColor : ThemeManager.SubText;
                else if (c is TextBox tb)
                {
                    tb.BackColor = ThemeManager.Surface;
                    tb.ForeColor = ThemeManager.TextColor;
                }
            }
            ThemeManager.StyleBtn(btnLogin, ThemeManager.BtnStyle.Primary);
            ThemeManager.StyleBtn(btnToggleTheme, ThemeManager.BtnStyle.Neutral);
            lnkRegister.LinkColor = ThemeManager.Accent;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            { lblError.Text = "Please enter username and password."; return; }

            if (_auth.Login(user, pass))
            {
                this.Hide();
                if (UserSession.IsAdmin) new AdminDashboard().ShowDialog();
                else new ClientDashboard().ShowDialog();
                this.Show();
                txtPassword.Clear();
            }
            else
            {
                lblError.Text = "Invalid credentials or account disabled.";
                txtPassword.Clear();
            }
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    // DotPanel — custom-painted circular accent selector
    // ══════════════════════════════════════════════════════════════════════════
    internal class DotPanel : Panel
    {
        public event Action Clicked;
        public bool IsActive { get; set; }

        private readonly Color _color;
        private bool _hovered;

        public DotPanel(Color color)
        {
            _color = color;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = Width;
            int h = Height;

            if (IsActive)
            {
                // Outer white ring
                int ringThick = 2;
                int ringGap = 3;
                int ringR = ringThick + ringGap;

                var outerR = new Rectangle(0, 0, w - 1, h - 1);
                using (var pen = new Pen(Color.White, ringThick))
                    g.DrawEllipse(pen, outerR);

                // Inner filled circle (smaller, inset by ring+gap)
                var innerR = new Rectangle(ringR, ringR, w - ringR * 2 - 1, h - ringR * 2 - 1);
                using (var br = new SolidBrush(_color))
                    g.FillEllipse(br, innerR);
            }
            else
            {
                // Normal: just the filled circle, slightly smaller when not hovered
                int pad = _hovered ? 2 : 4;
                var rect = new Rectangle(pad, pad, w - pad * 2 - 1, h - pad * 2 - 1);
                using (var br = new SolidBrush(_color))
                    g.FillEllipse(br, rect);

                // Subtle glow on hover
                if (_hovered)
                {
                    var glowR = new Rectangle(pad - 1, pad - 1,
                        w - (pad - 1) * 2, h - (pad - 1) * 2);
                    using (var pen = new Pen(Color.FromArgb(80, _color), 1.5f))
                        g.DrawEllipse(pen, glowR);
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hovered = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                Clicked?.Invoke();
            base.OnMouseClick(e);
        }

        // Make hit-testing circular (clicks outside the circle are ignored)
        protected override void OnSizeChanged(EventArgs e)
        {
            var path = new GraphicsPath();
            path.AddEllipse(0, 0, Width, Height);
            Region = new Region(path);
            base.OnSizeChanged(e);
        }
    }
}