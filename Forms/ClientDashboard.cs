using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Models;
using SmartExpenseTracker.Services;

namespace SmartExpenseTracker.Forms
{
    [System.ComponentModel.DesignerCategory("")]
    public class ClientDashboard : Form
    {
        // ── Win32: placeholder text for .NET Framework 4.7.2 ─────────────────
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, string lParam);
        private const uint EM_SETCUEBANNER = 0x1501;

        // ── Services ──────────────────────────────────────────────────────────
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();
        private readonly BudgetRepository _budgetRepo = new BudgetRepository();
        private readonly ReportService _reportSvc = new ReportService();
        private readonly RecurringService _recurringSvc = new RecurringService();

        // ── Controls ──────────────────────────────────────────────────────────
        private Label lblToday, lblWeek, lblMonth, lblPrediction;
        private Panel lblBudgetAlert;   // Panel so we can paint it nicely
        private Label lblAlertText;
        private DataGridView dgvExpenses, dgvBudgets;
        private DateTimePicker dtpFrom, dtpTo;
        private Button btnToggleTheme;
        private Panel pnlSidebar, pnlMain;
        private TextBox txtSearch;
        private Label lblSearchCount;
        private DonutChartPanel _chart;

        // ── State ─────────────────────────────────────────────────────────────
        private List<Expense> _allExpenses = new List<Expense>();
        private PrintDocument _printDoc;
        private List<Expense> _printExpenses;
        private List<Budget> _printBudgets;

        public ClientDashboard()
        {
            this.SuspendLayout();
            InitializeComponent();
            this.ResumeLayout(false);

            // Process recurring expenses on login
            _recurringSvc.ProcessDueExpenses(UserSession.UserId);
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense Tracker";
            this.Size = new Size(1280, 760);
            this.MinimumSize = new Size(1050, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.Background;

            BuildMain();
            BuildSidebar();
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);
        }

        // ══════════════════════════════════════════════════════════════════════
        // SIDEBAR
        // ══════════════════════════════════════════════════════════════════════
        private void BuildSidebar()
        {
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 215, BackColor = ThemeManager.SidebarBg };

            var pnlLogo = new Panel { Location = new Point(0, 0), Size = new Size(215, 72), BackColor = Color.Transparent };
            pnlLogo.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r = new Rectangle(16, 18, 36, 36);
                using (var br = new SolidBrush(ThemeManager.Accent))
                using (var p = ThemeManager.RoundedRect(r, 10)) g.FillPath(br, p);
                using (var br = new SolidBrush(Color.White))
                {
                    g.DrawString("$", new Font("Segoe UI Semibold", 14), br, new PointF(23, 22));
                    g.DrawString("SmartExpense", new Font("Segoe UI Semibold", 11), br, new PointF(60, 20));
                }
                using (var br = new SolidBrush(Color.FromArgb(90, 90, 140)))
                    g.DrawString("Tracker v1.0", new Font("Segoe UI", 8), br, new PointF(62, 38));
            };

            var pnlUser = new Panel { Location = new Point(0, 72), Size = new Size(215, 64), BackColor = Color.FromArgb(10, 255, 255, 255) };
            pnlUser.Paint += (s, e) =>
            {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(35, 255, 255, 255)))
                    g.DrawLine(pen, 16, 0, 199, 0);
                var av = new Rectangle(16, 13, 36, 36);
                using (var br = new LinearGradientBrush(av, ThemeManager.Accent, Color.FromArgb(255, 101, 132), 135f))
                    g.FillEllipse(br, av);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using (var br = new SolidBrush(Color.White))
                    g.DrawString(GetInitials(UserSession.FullName), new Font("Segoe UI Semibold", 11), br,
                        new RectangleF(av.X, av.Y, av.Width, av.Height), sf);
                using (var br = new SolidBrush(Color.White))
                    g.DrawString(UserSession.FullName ?? UserSession.Username, new Font("Segoe UI", 9, FontStyle.Bold), br, new PointF(58, 16));
                using (var br = new SolidBrush(Color.FromArgb(120, 120, 180)))
                    g.DrawString("Client Account", new Font("Segoe UI", 8), br, new PointF(58, 33));
            };

            var lblNav = new Label { Text = "MENU", Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = Color.FromArgb(80, 80, 130), AutoSize = false, Size = new Size(215, 20), Location = new Point(16, 144), BackColor = Color.Transparent };

            int ny = 166;
            var btnAdd = MakeNavBtn("  ➕  Add Expense", ny); ny += 40;
            var btnBudgets = MakeNavBtn("  📋  Manage Budgets", ny); ny += 40;
            var btnGoals = MakeNavBtn("  🎯  Savings Goals", ny); ny += 40;
            var btnCategories = MakeNavBtn("  🏷   Categories", ny); ny += 40;
            var btnProfile = MakeNavBtn("  👤  My Profile", ny); ny += 40;
            var btnPrint = MakeNavBtn("  🖨   Print Report", ny);

            btnAdd.Click += (s, e) => OpenAddEdit(null);
            btnBudgets.Click += (s, e) => { new ManageBudgetsForm(UserSession.UserId).ShowDialog(); LoadDashboard(); };
            btnGoals.Click += (s, e) => new SavingsGoalsForm().ShowDialog();
            btnCategories.Click += (s, e) => new ManageCategoriesForm().ShowDialog();
            btnProfile.Click += (s, e) => new ProfileForm().ShowDialog();
            btnPrint.Click += BtnPrint_Click;

            btnToggleTheme = new Button
            {
                Text = ThemeManager.IsDarkMode ? "  ☀  Light Mode" : "  🌙  Dark Mode",
                Location = new Point(8, pnlSidebar.Height - 92),
                Size = new Size(199, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(140, 140, 190),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            btnToggleTheme.FlatAppearance.BorderSize = 0;
            btnToggleTheme.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 255, 255, 255);
            btnToggleTheme.Click += (s, e) =>
            {
                ThemeManager.Toggle();
                btnToggleTheme.Text = ThemeManager.IsDarkMode ? "  ☀  Light Mode" : "  🌙  Dark Mode";
                ApplyTheme(); LoadDashboard();
            };

            var btnLogout = new Button
            {
                Text = "  🚪  Logout",
                Location = new Point(8, pnlSidebar.Height - 50),
                Size = new Size(199, 38),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                ForeColor = ThemeManager.Danger,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, ThemeManager.Danger.R, ThemeManager.Danger.G, ThemeManager.Danger.B);
            btnLogout.Click += (s, e) => { UserSession.Logout(); this.Close(); };
            pnlSidebar.Resize += (s, e) =>
            {
                btnToggleTheme.Location = new Point(8, pnlSidebar.Height - 92);
                btnLogout.Location = new Point(8, pnlSidebar.Height - 50);
            };

            pnlSidebar.Controls.AddRange(new Control[]
            {
                pnlLogo, pnlUser, lblNav,
                btnAdd, btnBudgets, btnGoals, btnCategories, btnProfile, btnPrint,
                btnToggleTheme, btnLogout
            });
        }

        private Button MakeNavBtn(string text, int y)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(8, y),
                Size = new Size(199, 38),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(155, 155, 210),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 255, 255, 255);
            return btn;
        }

        // ══════════════════════════════════════════════════════════════════════
        // MAIN CONTENT
        // ══════════════════════════════════════════════════════════════════════
        private void BuildMain()
        {
            pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Background, Padding = new Padding(22, 16, 22, 16) };

            // ── Topbar ────────────────────────────────────────────────────────
            var pnlTopbar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.Transparent };
            var lblTitle = new Label { Text = "Dashboard", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(0, 6) };
            var lblDate = new Label { Text = DateTime.Today.ToString("dddd, MMMM dd yyyy"), Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SubText, AutoSize = true, Location = new Point(1, 34) };

            var btnAddTop = new Button { Text = "  + Add Expense", Size = new Size(138, 34), Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnAddTop, ThemeManager.BtnStyle.Primary);
            btnAddTop.Click += (s, e) => OpenAddEdit(null);

            var btnExport = new Button { Text = "  Export Excel", Size = new Size(124, 34), Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Segoe UI", 9.5f), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnExport, ThemeManager.BtnStyle.Ghost);
            btnExport.Click += BtnExport_Click;

            pnlTopbar.Resize += (s, e) =>
            {
                btnAddTop.Location = new Point(pnlTopbar.Width - 140, 12);
                btnExport.Location = new Point(btnAddTop.Left - 132, 12);
            };
            pnlTopbar.Controls.AddRange(new Control[] { lblTitle, lblDate, btnExport, btnAddTop });

            // ── Budget alert strip (Panel so we paint rounded + colored) ──────
            lblBudgetAlert = new Panel { Dock = DockStyle.Top, Height = 0, BackColor = Color.Transparent };
            lblAlertText = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0) };
            lblBudgetAlert.Controls.Add(lblAlertText);
            lblBudgetAlert.Paint += (s, e) =>
            {
                if (lblBudgetAlert.Height == 0) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Color bg = Color.FromArgb(40, lblAlertText.ForeColor.R, lblAlertText.ForeColor.G, lblAlertText.ForeColor.B);
                using (var br = new SolidBrush(bg))
                using (var path = ThemeManager.RoundedRect(new Rectangle(0, 0, lblBudgetAlert.Width - 1, lblBudgetAlert.Height - 1), 6))
                    g.FillPath(br, path);
            };

            // ── Stat cards ────────────────────────────────────────────────────
            var pnlCards = new Panel { Dock = DockStyle.Top, Height = 108, BackColor = Color.Transparent, Padding = new Padding(0, 8, 0, 8) };
            var tbl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Color.Transparent, CellBorderStyle = TableLayoutPanelCellBorderStyle.None };
            for (int i = 0; i < 4; i++) tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            lblToday = BuildStatCard(tbl, 0, "TODAY", "₱0.00", ThemeManager.Accent);
            lblWeek = BuildStatCard(tbl, 1, "THIS WEEK", "₱0.00", ThemeManager.Success);
            lblMonth = BuildStatCard(tbl, 2, "THIS MONTH", "₱0.00", ThemeManager.Warning);
            lblPrediction = BuildStatCard(tbl, 3, "NEXT MONTH EST.", "₱0.00", ThemeManager.Info);
            pnlCards.Controls.Add(tbl);

            // ── Filter + Search ───────────────────────────────────────────────
            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = ThemeManager.Surface };
            pnlFilter.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.BorderColor, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlFilter.Width - 1, pnlFilter.Height - 1);
            };

            var lblFrom = new Label { Text = "From:", Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SubText, AutoSize = true, Location = new Point(14, 16) };
            dtpFrom = new DateTimePicker { Location = new Point(60, 11), Size = new Size(122, 28), Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), Font = new Font("Segoe UI", 9) };
            var lblTo = new Label { Text = "To:", Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SubText, AutoSize = true, Location = new Point(192, 16) };
            dtpTo = new DateTimePicker { Location = new Point(214, 11), Size = new Size(122, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today, Font = new Font("Segoe UI", 9) };

            var btnFilter = new Button { Text = "Filter", Location = new Point(346, 11), Size = new Size(68, 28), Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnFilter, ThemeManager.BtnStyle.Primary);
            btnFilter.Click += (s, e) => { txtSearch.Clear(); LoadExpenses(); };

            var btnRefresh = new Button { Text = "↺", Location = new Point(422, 11), Size = new Size(34, 28), Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnRefresh, ThemeManager.BtnStyle.Neutral);
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); LoadDashboard(); };

            // Search box — use EM_SETCUEBANNER instead of PlaceholderText (works in .NET 4.7.2)
            var lblSearchIcon = new Label { Text = "🔍", Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.SubText, AutoSize = true, Location = new Point(466, 16) };
            txtSearch = new TextBox
            {
                Location = new Point(488, 12),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 9.5f),
                BackColor = ThemeManager.Background,
                ForeColor = ThemeManager.TextColor,
                BorderStyle = BorderStyle.FixedSingle
            };
            // Set placeholder after handle is created (safe for .NET 4.7.2)
            txtSearch.HandleCreated += (s, e) =>
                SendMessage(txtSearch.Handle, EM_SETCUEBANNER, IntPtr.Zero, "Search category or description…");
            txtSearch.TextChanged += (s, e) => FilterExpenses();

            lblSearchCount = new Label { Text = "", Font = new Font("Segoe UI", 8), ForeColor = ThemeManager.SubText, AutoSize = true, Location = new Point(698, 17) };

            pnlFilter.Controls.AddRange(new Control[] { lblFrom, dtpFrom, lblTo, dtpTo, btnFilter, btnRefresh, lblSearchIcon, txtSearch, lblSearchCount });

            // ── Grid header ───────────────────────────────────────────────────
            var pnlGridHeader = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.Transparent };
            var lblExpTitle = new Label { Text = "Recent Expenses", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(0, 8) };

            var btnDelete = new Button { Text = "Delete", Size = new Size(80, 28), Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnDelete, ThemeManager.BtnStyle.Danger);
            btnDelete.Click += BtnDelete_Click;

            var btnEdit = new Button { Text = "Edit", Size = new Size(76, 28), Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Segoe UI", 9), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnEdit, ThemeManager.BtnStyle.Neutral);
            btnEdit.Click += (s, e) => { var ex = GetSelectedExpense(); if (ex != null) OpenAddEdit(ex); };

            pnlGridHeader.Resize += (s, e) =>
            {
                btnDelete.Location = new Point(pnlGridHeader.Width - 82, 5);
                btnEdit.Location = new Point(btnDelete.Left - 84, 5);
            };
            pnlGridHeader.Controls.AddRange(new Control[] { lblExpTitle, btnEdit, btnDelete });

            // ── Grid area ─────────────────────────────────────────────────────
            var pnlGrids = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

            dgvExpenses = new DataGridView();
            ThemeManager.StyleGrid(dgvExpenses);

            // Right column: Chart (top) + Budget Status (bottom)
            var lblChartTitle = new Label { Text = "Spending by Category", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ThemeManager.TextColor, AutoSize = true };
            _chart = new DonutChartPanel { BackColor = Color.Transparent };
            var lblBudTitle = new Label { Text = "Budget Status", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = ThemeManager.TextColor, AutoSize = true };
            dgvBudgets = new DataGridView();
            ThemeManager.StyleGrid(dgvBudgets);

            pnlGrids.Controls.AddRange(new Control[] { dgvExpenses, lblChartTitle, _chart, lblBudTitle, dgvBudgets });
            pnlGrids.Resize += (s, e) =>
            {
                int w = pnlGrids.Width;
                int h = pnlGrids.Height;
                int expW = (int)(w * 0.55);
                int rightX = expW + 12;
                int rightW = w - rightX;

                dgvExpenses.SetBounds(0, 0, expW, h);

                // Right column layout
                int chartH = Math.Min(220, h / 2);
                lblChartTitle.Location = new Point(rightX, 0);
                _chart.SetBounds(rightX, 22, rightW, chartH);

                int budY = chartH + 30;
                lblBudTitle.Location = new Point(rightX, budY - 22);
                dgvBudgets.SetBounds(rightX, budY, rightW, h - budY);
            };

            // Assembly order: Fill first, then Top panels in reverse visual order
            pnlMain.Controls.Add(pnlGrids);
            pnlMain.Controls.Add(pnlGridHeader);
            pnlMain.Controls.Add(pnlFilter);
            pnlMain.Controls.Add(pnlCards);
            pnlMain.Controls.Add(lblBudgetAlert);
            pnlMain.Controls.Add(pnlTopbar);
        }

        private Label BuildStatCard(TableLayoutPanel tbl, int col, string title, string value, Color accent)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Card, Margin = new Padding(0, 0, col < 3 ? 10 : 0, 0) };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(ThemeManager.BorderColor, 1))
                using (var path = ThemeManager.RoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 10))
                    g.DrawPath(pen, path);
                using (var br = new SolidBrush(accent))
                    g.FillRectangle(br, 0, 12, 3, card.Height - 24);
            };
            var lblT = new Label { Text = title, Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = ThemeManager.SubText, AutoSize = false, Size = new Size(200, 18), Location = new Point(14, 12), BackColor = Color.Transparent };
            var lblV = new Label { Text = value, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = accent, AutoSize = false, Size = new Size(200, 36), Location = new Point(14, 32), BackColor = Color.Transparent };
            card.Controls.AddRange(new Control[] { lblT, lblV });
            tbl.Controls.Add(card, col, 0);
            return lblV;
        }

        private void ApplyTheme()
        {
            this.BackColor = ThemeManager.Background;
            pnlMain.BackColor = ThemeManager.Background;
            pnlSidebar.BackColor = ThemeManager.SidebarBg;
            txtSearch.BackColor = ThemeManager.Background;
            txtSearch.ForeColor = ThemeManager.TextColor;
            ThemeManager.StyleGrid(dgvExpenses);
            ThemeManager.StyleGrid(dgvBudgets);
            this.Invalidate(true);
        }

        // ══════════════════════════════════════════════════════════════════════
        // DATA LOADING
        // ══════════════════════════════════════════════════════════════════════
        private void LoadDashboard()
        {
            int uid = UserSession.UserId;
            var now = DateTime.Today;
            lblToday.Text = "₱" + _reportSvc.GetTodayTotal(uid).ToString("N2");
            lblWeek.Text = "₱" + _reportSvc.GetWeekTotal(uid).ToString("N2");
            lblMonth.Text = "₱" + _reportSvc.GetMonthTotal(uid, now.Month, now.Year).ToString("N2");
            lblPrediction.Text = "₱" + _reportSvc.PredictNextMonth(uid, now.Month, now.Year).ToString("N2");
            LoadExpenses();
            LoadBudgets();
            LoadChart();
        }

        private void LoadExpenses()
        {
            _allExpenses = _expRepo.GetByUserAndDateRange(UserSession.UserId, dtpFrom.Value, dtpTo.Value);
            FilterExpenses();
        }

        private void FilterExpenses()
        {
            string kw = txtSearch?.Text?.Trim().ToLower() ?? "";
            var filtered = string.IsNullOrEmpty(kw)
                ? _allExpenses
                : _allExpenses.Where(e =>
                    (e.Description ?? "").ToLower().Contains(kw) ||
                    (e.CategoryName ?? "").ToLower().Contains(kw)).ToList();

            dgvExpenses.DataSource = filtered.Select(e => new
            {
                ID = e.ExpenseId,
                Date = e.ExpenseDate.ToString("MMM dd, yyyy"),
                Category = e.CategoryName,
                Amount = "₱" + e.Amount.ToString("N2"),
                Description = e.Description,
                Recurring = e.IsRecurring ? "🔄" : ""
            }).ToList();

            if (lblSearchCount != null)
            {
                lblSearchCount.Text = string.IsNullOrEmpty(kw)
                    ? $"{filtered.Count} records"
                    : $"{filtered.Count} of {_allExpenses.Count} results";
                lblSearchCount.ForeColor = string.IsNullOrEmpty(kw) ? ThemeManager.SubText : ThemeManager.Accent;
            }
        }

        private void LoadBudgets()
        {
            var now = DateTime.Today;
            var budgets = _budgetRepo.GetBudgetsWithSpending(UserSession.UserId, now.Month, now.Year);

            dgvBudgets.DataSource = budgets.Select(b => new
            {
                Category = b.CategoryName,
                Limit = "₱" + b.AmountLimit.ToString("N2"),
                Spent = "₱" + b.AmountSpent.ToString("N2"),
                Status = b.IsExceeded ? "⚠ Over!" : "✓ OK"
            }).ToList();

            // Color rows by status
            foreach (DataGridViewRow row in dgvBudgets.Rows)
                if (row.Cells["Status"].Value?.ToString().Contains("Over") == true)
                {
                    row.DefaultCellStyle.ForeColor = ThemeManager.Danger;
                    row.DefaultCellStyle.BackColor = Color.FromArgb(28, ThemeManager.Danger.R, ThemeManager.Danger.G, ThemeManager.Danger.B);
                }

            // ── Smart budget alert with severity levels ────────────────────────
            int exceeded = budgets.Count(b => b.IsExceeded);
            int nearLimit = budgets.Count(b => !b.IsExceeded && b.AmountLimit > 0
                            && (b.AmountSpent / b.AmountLimit) >= 0.75m);

            if (exceeded > 0)
            {
                lblAlertText.Text = $"   ⛔  {exceeded} budget(s) EXCEEDED this month! Review your spending.";
                lblAlertText.ForeColor = ThemeManager.Danger;
                lblBudgetAlert.Height = 34;
            }
            else if (nearLimit > 0)
            {
                // Check if any is at 90%+
                bool critical = budgets.Any(b => b.AmountLimit > 0 && (b.AmountSpent / b.AmountLimit) >= 0.9m);
                lblAlertText.Text = critical
                    ? $"   ⚠  {nearLimit} budget(s) above 90% — approaching limit!"
                    : $"   ℹ  {nearLimit} budget(s) above 75% — watch your spending.";
                lblAlertText.ForeColor = critical ? ThemeManager.Warning : ThemeManager.Info;
                lblBudgetAlert.Height = 34;
            }
            else
            {
                lblAlertText.Text = "";
                lblBudgetAlert.Height = 0;
            }
            lblBudgetAlert.Invalidate();
        }

        private void LoadChart()
        {
            var now = DateTime.Today;
            var breakdown = _reportSvc.GetCategoryBreakdown(UserSession.UserId, now.Month, now.Year);
            _chart.SetData(breakdown);
        }

        // ══════════════════════════════════════════════════════════════════════
        // PRINT
        // ══════════════════════════════════════════════════════════════════════
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            var now = DateTime.Today;
            _printExpenses = _expRepo.GetByUserAndDateRange(UserSession.UserId, dtpFrom.Value, dtpTo.Value);
            _printBudgets = _budgetRepo.GetBudgetsWithSpending(UserSession.UserId, now.Month, now.Year);

            _printDoc = new PrintDocument();
            _printDoc.DocumentName = $"SmartExpense Report — {now:MMMM yyyy}";
            _printDoc.PrintPage += PrintDoc_PrintPage;

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = _printDoc;
                preview.Width = 900;
                preview.Height = 700;
                preview.Text = "Print Preview — SmartExpense Report";
                preview.ShowDialog();
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            var now = DateTime.Today;
            int x = 60, pageW = (int)e.PageBounds.Width - 120, y = 48;

            // Header
            using (var br = new SolidBrush(Color.FromArgb(108, 99, 255)))
                g.DrawString("SmartExpense Tracker", new Font("Segoe UI", 20, FontStyle.Bold), br, x, y);
            y += 30;
            using (var br = new SolidBrush(Color.Gray))
            using (var f = new Font("Segoe UI", 9))
            {
                g.DrawString($"Monthly Report — {now:MMMM yyyy}", f, br, x, y);
                g.DrawString($"Generated: {DateTime.Now:MMM dd yyyy  hh:mm tt}", f, br, x + 260, y);
                g.DrawString($"Account: {UserSession.FullName}  (@{UserSession.Username})", f, br, x, y + 14);
            }
            y += 38;
            using (var pen = new Pen(Color.FromArgb(108, 99, 255), 2))
                g.DrawLine(pen, x, y, x + pageW, y);
            y += 14;

            // Summary
            PrintSectionHeader(g, "SPENDING SUMMARY", x, ref y);
            var items = new[] {
                ("Today",      "₱" + _reportSvc.GetTodayTotal(UserSession.UserId).ToString("N2"),                              Color.FromArgb(108,99,255)),
                ("This Week",  "₱" + _reportSvc.GetWeekTotal(UserSession.UserId).ToString("N2"),                               Color.FromArgb(52,199,123)),
                ("This Month", "₱" + _reportSvc.GetMonthTotal(UserSession.UserId, now.Month, now.Year).ToString("N2"),         Color.FromArgb(245,171,53)),
                ("Next Est.",  "₱" + _reportSvc.PredictNextMonth(UserSession.UserId, now.Month, now.Year).ToString("N2"),      Color.FromArgb(58,180,220)),
            };
            int cw = pageW / 4 - 6;
            for (int i = 0; i < items.Length; i++)
            {
                int cx = x + i * (cw + 8);
                g.DrawRectangle(new Pen(items[i].Item3, 1.5f), cx, y, cw, 52);
                g.FillRectangle(new SolidBrush(items[i].Item3), cx, y, 3, 52);
                using (var br = new SolidBrush(Color.Gray))
                    g.DrawString(items[i].Item1, new Font("Segoe UI", 7.5f, FontStyle.Bold), br, cx + 7, y + 7);
                using (var br = new SolidBrush(items[i].Item3))
                    g.DrawString(items[i].Item2, new Font("Segoe UI", 12, FontStyle.Bold), br, cx + 7, y + 22);
            }
            y += 68;

            // Budgets
            PrintSectionHeader(g, "BUDGET STATUS", x, ref y);
            PrintTableRow(g, x, y, pageW, new[] { "Category", "Limit", "Spent", "Remaining", "Status" }, new[] { .3f, .17f, .17f, .17f, .19f }, true);
            y += 20;
            foreach (var b in _printBudgets)
            {
                bool over = b.IsExceeded;
                PrintTableRow(g, x, y, pageW,
                    new[] { b.CategoryName, "₱"+b.AmountLimit.ToString("N2"), "₱"+b.AmountSpent.ToString("N2"),
                            "₱"+(b.AmountLimit-b.AmountSpent).ToString("N2"), over ? "⚠ Over" : "✓ OK" },
                    new[] { .3f, .17f, .17f, .17f, .19f }, false, over ? Color.FromArgb(200, 50, 50) : Color.FromArgb(50, 50, 60));
                y += 18;
            }
            y += 14;

            // Expenses
            PrintSectionHeader(g, $"EXPENSE DETAILS  ({dtpFrom.Value:MMM dd} – {dtpTo.Value:MMM dd, yyyy})", x, ref y);
            PrintTableRow(g, x, y, pageW, new[] { "Date", "Category", "Amount", "Description" }, new[] { .18f, .22f, .16f, .44f }, true);
            y += 20;
            foreach (var exp in _printExpenses)
            {
                if (y > e.PageBounds.Height - 80) break;
                PrintTableRow(g, x, y, pageW,
                    new[] { exp.ExpenseDate.ToString("MMM dd, yyyy"), exp.CategoryName, "₱" + exp.Amount.ToString("N2"), exp.Description ?? "" },
                    new[] { .18f, .22f, .16f, .44f });
                y += 18;
            }

            // Total
            decimal total = _printExpenses.Sum(ex => ex.Amount);
            y += 6;
            using (var pen = new Pen(Color.FromArgb(108, 99, 255), 1)) g.DrawLine(pen, x + (int)(pageW * .58f), y, x + pageW, y);
            y += 6;
            using (var f = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var br = new SolidBrush(Color.FromArgb(108, 99, 255)))
            {
                g.DrawString("TOTAL", f, br, x + (int)(pageW * .58f), y);
                g.DrawString("₱" + total.ToString("N2"), f, br, x + (int)(pageW * .75f), y);
            }

            // Footer
            int footY = (int)e.PageBounds.Height - 36;
            using (var pen = new Pen(Color.LightGray)) g.DrawLine(pen, x, footY, x + pageW, footY);
            using (var f = new Font("Segoe UI", 8)) using (var br = new SolidBrush(Color.LightGray))
                g.DrawString("SmartExpense Tracker  •  Confidential", f, br, x, footY + 8);

            e.HasMorePages = false;
        }

        private void PrintSectionHeader(Graphics g, string text, int x, ref int y)
        {
            using (var f = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var br = new SolidBrush(Color.FromArgb(50, 50, 70)))
                g.DrawString(text, f, br, x, y);
            y += 20;
        }

        private void PrintTableRow(Graphics g, int x, int y, int totalW, string[] cells, float[] ratios,
            bool isHeader = false, Color? textColor = null)
        {
            Color text = isHeader ? Color.White : (textColor ?? Color.FromArgb(40, 40, 60));
            var font = new Font("Segoe UI", isHeader ? 8.5f : 8f, isHeader ? FontStyle.Bold : FontStyle.Regular);
            if (isHeader) g.FillRectangle(new SolidBrush(Color.FromArgb(108, 99, 255)), x, y, totalW, 18);
            else using (var pen = new Pen(Color.FromArgb(225, 225, 235), 0.5f)) g.DrawLine(pen, x, y + 17, x + totalW, y + 17);
            int cx = x + 5;
            for (int i = 0; i < cells.Length; i++)
            {
                int cw = (int)(totalW * ratios[i]);
                g.DrawString(cells[i], font, new SolidBrush(text), new RectangleF(cx, y + 3, cw - 4, 14),
                    new StringFormat { Trimming = StringTrimming.EllipsisCharacter });
                cx += cw;
            }
            font.Dispose();
        }

        // ── Actions ───────────────────────────────────────────────────────────
        private Expense GetSelectedExpense()
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            { MessageBox.Show("Select an expense first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information); return null; }
            int id = (int)dgvExpenses.SelectedRows[0].Cells["ID"].Value;
            return _allExpenses.FirstOrDefault(e => e.ExpenseId == id);
        }

        private void OpenAddEdit(Expense existing)
        {
            var form = new AddEditExpenseForm(existing);
            form.ShowDialog();
            if (form.Saved) LoadDashboard();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var expense = GetSelectedExpense();
            if (expense == null) return;
            if (MessageBox.Show($"Delete ₱{expense.Amount:N2} — {expense.CategoryName}?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { _expRepo.Delete(expense.ExpenseId); LoadDashboard(); }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            var now = DateTime.Today;
            using (var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = $"Expenses_{now:MMM_yyyy}" })
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _reportSvc.ExportToExcel(UserSession.UserId, now.Month, now.Year, sfd.FileName);
                    MessageBox.Show("Exported successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
        }

        private static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "?";
            var p = name.Trim().Split(' ');
            return p.Length >= 2 ? $"{p[0][0]}{p[p.Length - 1][0]}" : name[0].ToString().ToUpper();
        }
    }

    // ══════════════════════════════════════════════════════════════════════════
    // DONUT CHART PANEL — custom-painted, no extra references needed
    // ══════════════════════════════════════════════════════════════════════════
    internal class DonutChartPanel : Panel
    {
        private Dictionary<string, decimal> _data = new Dictionary<string, decimal>();

        private static readonly Color[] Palette =
        {
            Color.FromArgb(108, 99, 255),
            Color.FromArgb(255, 101, 132),
            Color.FromArgb(67,  233, 123),
            Color.FromArgb(245, 171, 53),
            Color.FromArgb(58,  180, 220),
            Color.FromArgb(200, 100, 255),
            Color.FromArgb(255, 180, 60),
            Color.FromArgb(80,  220, 180),
        };

        public DonutChartPanel() { DoubleBuffered = true; }

        public void SetData(Dictionary<string, decimal> data)
        {
            _data = data ?? new Dictionary<string, decimal>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_data == null || _data.Count == 0)
            {
                using (var br = new SolidBrush(ThemeManager.SubText))
                using (var f = new Font("Segoe UI", 9))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("No expense data this month", f, br, new RectangleF(0, 0, Width, Height), sf);
                }
                return;
            }

            decimal total = _data.Values.Sum();
            if (total == 0) return;

            // Chart dimensions
            int size = Math.Min(Width / 2 - 10, Height - 20);
            size = Math.Max(size, 60);
            int cx = size / 2 + 10;
            int cy = Height / 2;
            int outer = size / 2;
            int inner = (int)(outer * 0.52f);   // donut hole

            var chartR = new Rectangle(cx - outer, cy - outer, outer * 2, outer * 2);
            var holeR = new Rectangle(cx - inner, cy - inner, inner * 2, inner * 2);

            // Draw slices
            float startAngle = -90f;
            int colorIdx = 0;
            var segments = _data.ToList();

            foreach (var kv in segments)
            {
                float sweep = (float)(kv.Value / total) * 360f;
                using (var br = new SolidBrush(Palette[colorIdx % Palette.Length]))
                    g.FillPie(br, chartR, startAngle, sweep);
                startAngle += sweep;
                colorIdx++;
            }

            // Punch out the hole
            using (var br = new SolidBrush(ThemeManager.Card))
                g.FillEllipse(br, holeR);

            // Center total text
            using (var br = new SolidBrush(ThemeManager.TextColor))
            using (var f = new Font("Segoe UI", 8f, FontStyle.Bold))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("₱" + total.ToString("N0"), f, br, new RectangleF(holeR.X, holeR.Y, holeR.Width, holeR.Height), sf);
            }

            // Legend on the right
            int legendX = cx + outer + 16;
            int legendY = Math.Max(4, cy - segments.Count * 18 / 2);
            colorIdx = 0;

            foreach (var kv in segments)
            {
                if (legendX + 10 > Width) break;
                Color c = Palette[colorIdx % Palette.Length];
                float pct = (float)(kv.Value / total) * 100f;

                // Color dot
                using (var br = new SolidBrush(c))
                    g.FillEllipse(br, legendX, legendY + 3, 10, 10);

                // Label
                string label = kv.Key.Length > 14 ? kv.Key.Substring(0, 12) + "…" : kv.Key;
                using (var br = new SolidBrush(ThemeManager.TextColor))
                using (var f = new Font("Segoe UI", 8f))
                    g.DrawString($"{label}  {pct:0}%", f, br, legendX + 14, legendY + 1);

                legendY += 18;
                colorIdx++;
            }
        }
    }
}