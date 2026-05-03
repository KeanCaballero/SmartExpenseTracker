using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SmartExpenseTracker.Helpers
{
    public static class ThemeManager
    {
        public static bool IsDarkMode { get; private set; } = true;

        // ── Custom accent (set by color dot buttons) ──────────────────────────
        private static Color? _customAccent = null;
        public static void SetAccent(Color color) => _customAccent = color;

        // ── Dark palette ──────────────────────────────────────────────────────
        public static Color DarkBackground => Color.FromArgb(15, 17, 26);
        public static Color DarkSurface => Color.FromArgb(22, 25, 38);
        public static Color DarkCard => Color.FromArgb(28, 32, 48);
        public static Color DarkHover => Color.FromArgb(38, 43, 64);
        public static Color DarkAccentBase => Color.FromArgb(108, 99, 255);
        public static Color DarkText => Color.FromArgb(232, 232, 245);
        public static Color DarkSubText => Color.FromArgb(130, 130, 165);
        public static Color DarkBorder => Color.FromArgb(42, 46, 68);

        // ── Light palette ─────────────────────────────────────────────────────
        public static Color LightBackground => Color.FromArgb(244, 245, 250);
        public static Color LightSurface => Color.FromArgb(255, 255, 255);
        public static Color LightCard => Color.FromArgb(255, 255, 255);
        public static Color LightHover => Color.FromArgb(237, 238, 248);
        public static Color LightAccentBase => Color.FromArgb(108, 99, 255);
        public static Color LightText => Color.FromArgb(18, 18, 32);
        public static Color LightSubText => Color.FromArgb(100, 100, 130);
        public static Color LightBorder => Color.FromArgb(218, 220, 235);

        // ── Semantic colors (same in both modes) ──────────────────────────────
        public static Color Success => Color.FromArgb(52, 199, 123);
        public static Color Danger => Color.FromArgb(239, 80, 110);
        public static Color Warning => Color.FromArgb(245, 171, 53);
        public static Color Info => Color.FromArgb(58, 180, 220);

        // ── Active theme accessors ────────────────────────────────────────────
        public static Color Background => IsDarkMode ? DarkBackground : LightBackground;
        public static Color Surface => IsDarkMode ? DarkSurface : LightSurface;
        public static Color Card => IsDarkMode ? DarkCard : LightCard;
        public static Color Hover => IsDarkMode ? DarkHover : LightHover;
        // Accent: use custom color if set, otherwise fall back to default
        public static Color Accent => _customAccent
                                           ?? (IsDarkMode ? DarkAccentBase : LightAccentBase);
        public static Color TextColor => IsDarkMode ? DarkText : LightText;
        public static Color SubText => IsDarkMode ? DarkSubText : LightSubText;
        public static Color BorderColor => IsDarkMode ? DarkBorder : LightBorder;
        public static Color SidebarBg => IsDarkMode
            ? Color.FromArgb(18, 20, 35) : Color.FromArgb(37, 33, 82);

        public static void Toggle() => IsDarkMode = !IsDarkMode;

        // ── Apply to any form ─────────────────────────────────────────────────
        public static void Apply(Form form)
        {
            form.BackColor = Background;
            ApplyToControl(form);
        }

        private static void ApplyToControl(Control control)
        {
            switch (control)
            {
                case DataGridView dgv:
                    dgv.BackgroundColor = Surface;
                    dgv.GridColor = BorderColor;
                    dgv.DefaultCellStyle.BackColor = Surface;
                    dgv.DefaultCellStyle.ForeColor = TextColor;
                    dgv.DefaultCellStyle.SelectionBackColor = Hover;
                    dgv.DefaultCellStyle.SelectionForeColor = TextColor;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor =
                        IsDarkMode ? Color.FromArgb(24, 28, 42) : Color.FromArgb(248, 249, 254);
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarBg;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(160, 160, 200);
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                    return;
                case TextBox tb:
                    tb.BackColor = Surface;
                    tb.ForeColor = TextColor;
                    return;
                case ComboBox cb:
                    cb.BackColor = Surface;
                    cb.ForeColor = TextColor;
                    return;
                case Panel p when !(p.Parent is Panel):
                    p.BackColor = Background;
                    break;
            }

            foreach (Control child in control.Controls)
                ApplyToControl(child);
        }

        // ── Rounded rectangle path ────────────────────────────────────────────
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ── Style a button ────────────────────────────────────────────────────
        public enum BtnStyle { Primary, Ghost, Danger, Success, Neutral }

        public static void StyleBtn(Button btn, BtnStyle style = BtnStyle.Primary)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;

            switch (style)
            {
                case BtnStyle.Primary:
                    btn.BackColor = Accent;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(88, 79, 220);
                    break;
                case BtnStyle.Danger:
                    btn.BackColor = Danger;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 80);
                    break;
                case BtnStyle.Success:
                    btn.BackColor = Success;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 170, 100);
                    break;
                case BtnStyle.Ghost:
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Accent;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Accent;
                    btn.FlatAppearance.MouseOverBackColor =
                        Color.FromArgb(25, Accent.R, Accent.G, Accent.B);
                    break;
                case BtnStyle.Neutral:
                    btn.BackColor = IsDarkMode ? DarkHover : LightHover;
                    btn.ForeColor = TextColor;
                    btn.FlatAppearance.MouseOverBackColor =
                        IsDarkMode ? Color.FromArgb(50, 55, 80) : Color.FromArgb(224, 225, 240);
                    break;
            }
        }

        // ── Style a DataGridView ──────────────────────────────────────────────
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Surface;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderColor;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.Font = new Font("Segoe UI", 9.5f);

            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(160, 160, 200);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            dgv.DefaultCellStyle.BackColor = Surface;
            dgv.DefaultCellStyle.ForeColor = TextColor;
            dgv.DefaultCellStyle.SelectionBackColor = Hover;
            dgv.DefaultCellStyle.SelectionForeColor = TextColor;
            dgv.DefaultCellStyle.Padding = new Padding(8, 5, 8, 5);
            dgv.RowTemplate.Height = 40;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                IsDarkMode ? Color.FromArgb(24, 28, 42) : Color.FromArgb(248, 249, 254);
        }
    }
}