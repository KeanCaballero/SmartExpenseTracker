using System.Drawing;
using System.Windows.Forms;

namespace SmartExpenseTracker.Helpers
{
    public static class ThemeManager
    {
        public static bool IsDarkMode { get; private set; } = false;

        // Dark theme colors
        public static Color DarkBackground => Color.FromArgb(18, 18, 30);
        public static Color DarkSurface => Color.FromArgb(28, 28, 45);
        public static Color DarkCard => Color.FromArgb(38, 38, 58);
        public static Color DarkAccent => Color.FromArgb(108, 99, 255);
        public static Color DarkText => Color.FromArgb(230, 230, 240);
        public static Color DarkSubText => Color.FromArgb(140, 140, 160);

        // Light theme colors
        public static Color LightBackground => Color.FromArgb(245, 246, 250);
        public static Color LightSurface => Color.White;
        public static Color LightCard => Color.FromArgb(255, 255, 255);
        public static Color LightAccent => Color.FromArgb(108, 99, 255);
        public static Color LightText => Color.FromArgb(20, 20, 35);
        public static Color LightSubText => Color.FromArgb(100, 100, 120);

        public static Color Background => IsDarkMode ? DarkBackground : LightBackground;
        public static Color Surface => IsDarkMode ? DarkSurface : LightSurface;
        public static Color Card => IsDarkMode ? DarkCard : LightCard;
        public static Color Accent => IsDarkMode ? DarkAccent : LightAccent;
        public static Color TextColor => IsDarkMode ? DarkText : LightText;
        public static Color SubText => IsDarkMode ? DarkSubText : LightSubText;

        public static void Toggle()
        {
            IsDarkMode = !IsDarkMode;
        }

        public static void Apply(Form form)
        {
            ApplyToControl(form);
        }

        private static void ApplyToControl(Control control)
        {
            if (control is DataGridView dgv)
            {
                dgv.BackgroundColor = Surface;
                dgv.DefaultCellStyle.BackColor = Surface;
                dgv.DefaultCellStyle.ForeColor = TextColor;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Accent;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.GridColor = IsDarkMode ? Color.FromArgb(55, 55, 75) : Color.FromArgb(220, 220, 230);
            }
            else if (control is Panel || control is Form || control is GroupBox)
            {
                control.BackColor = Background;
                control.ForeColor = TextColor;
            }
            else if (control is Button btn)
            {
                btn.BackColor = Accent;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
            else if (control is Label lbl)
            {
                lbl.ForeColor = TextColor;
            }
            else if (control is TextBox || control is ComboBox || control is DateTimePicker)
            {
                control.BackColor = Surface;
                control.ForeColor = TextColor;
            }

            foreach (Control child in control.Controls)
                ApplyToControl(child);
        }
    }
}
