using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Models;
using SmartExpenseTracker.Services;

namespace SmartExpenseTracker.Forms
{
    public class ClientDashboard : Form
    {
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();
        private readonly BudgetRepository _budgetRepo = new BudgetRepository();
        private readonly ReportService _reportSvc = new ReportService();

        // Stat cards
        private Label lblToday, lblWeek, lblMonth, lblPrediction;
        private DataGridView dgvExpenses;
        private DataGridView dgvBudgets;
        private Button btnAdd, btnEdit, btnDelete, btnExport, btnLogout, btnToggleTheme;
        private ComboBox cmbFilterCategory;
        private DateTimePicker dtpFrom, dtpTo;
        private Label lblWelcome, lblBudgetAlert;
        private Panel pnlSidebar, pnlMain;

        public ClientDashboard()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense Tracker - Dashboard";
            this.Size = new Size(1200, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.Background;
            this.MinimumSize = new Size(900, 600);

            // === SIDEBAR ===
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = Color.FromArgb(28, 20, 60)
            };

            var lblAppLogo = new Label
            {
                Text = "💰",
                Font = new Font("Segoe UI", 30),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(200, 60),
                Location = new Point(0, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblApp = new Label
            {
                Text = "SmartExpense",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(200, 30),
                Location = new Point(0, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblWelcome = new Label
            {
                Text = $"Hi, {UserSession.FullName.Split(' ')[0]}!",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(180, 170, 220),
                AutoSize = false,
                Size = new Size(200, 25),
                Location = new Point(0, 112),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var sep = new Panel { BackColor = Color.FromArgb(80, 70, 120), Location = new Point(20, 148), Size = new Size(160, 1) };

            btnAdd = SidebarButton("➕  Add Expense", 170);
            btnAdd.Click += (s, e) => OpenAddEdit(null);

            var btnBudget = SidebarButton("📋  Manage Budgets", 220);
            btnBudget.Click += (s, e) => new ManageBudgetsForm(UserSession.UserId).ShowDialog();

            var btnCategories = SidebarButton("🏷️  Categories", 270);
            btnCategories.Click += (s, e) => new ManageCategoriesForm().ShowDialog();

            var btnProfile = SidebarButton("👤  My Profile", 320);
            btnProfile.Click += (s, e) => new ProfileForm().ShowDialog();

            btnToggleTheme = SidebarButton("🌙  Dark Mode", 400);
            btnToggleTheme.Click += (s, e) =>
            {
                ThemeManager.Toggle();
                btnToggleTheme.Text = ThemeManager.IsDarkMode ? "☀️  Light Mode" : "🌙  Dark Mode";
                LoadDashboard();
            };

            btnLogout = SidebarButton("🚪  Logout", 450);
            btnLogout.BackColor = Color.FromArgb(180, 40, 60);
            btnLogout.Click += (s, e) =>
            {
                UserSession.Logout();
                this.Close();
            };

            pnlSidebar.Controls.AddRange(new Control[] {
                lblAppLogo, lblApp, lblWelcome, sep,
                btnAdd, btnBudget, btnCategories, btnProfile,
                btnToggleTheme, btnLogout
            });

            // === MAIN AREA ===
            pnlMain = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

            // Summary cards row
            var pnlCards = new Panel { Location = new Point(20, 20), Size = new Size(940, 110) };

            lblToday = StatCard(pnlCards, "Today", "₱0.00", 0, Color.FromArgb(108, 99, 255));
            lblWeek = StatCard(pnlCards, "This Week", "₱0.00", 235, Color.FromArgb(30, 160, 130));
            lblMonth = StatCard(pnlCards, "This Month", "₱0.00", 470, Color.FromArgb(220, 100, 40));
            lblPrediction = StatCard(pnlCards, "Next Month Est.", "₱0.00", 705, Color.FromArgb(60, 120, 200));

            // Budget alert label
            lblBudgetAlert = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(220, 60, 60),
                AutoSize = false,
                Size = new Size(940, 25),
                Location = new Point(20, 140)
            };

            // Filter row
            var pnlFilter = new Panel { Location = new Point(20, 170), Size = new Size(940, 40) };
            var lblFrom = new Label { Text = "From:", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(0, 12) };
            dtpFrom = new DateTimePicker { Location = new Point(40, 8), Size = new Size(130, 28), Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
            var lblTo = new Label { Text = "To:", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(180, 12) };
            dtpTo = new DateTimePicker { Location = new Point(205, 8), Size = new Size(130, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            var btnFilter = new Button
            {
                Text = "🔍 Filter",
                Location = new Point(350, 6),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnFilter.FlatAppearance.BorderSize = 0;
            btnFilter.Click += (s, e) => LoadExpenses();

            var btnRefresh = new Button
            {
                Text = "↺ Refresh",
                Location = new Point(455, 6),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeManager.Card,
                ForeColor = ThemeManager.TextColor,
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => LoadDashboard();

            btnExport = new Button
            {
                Text = "📊 Export Excel",
                Location = new Point(760, 6),
                Size = new Size(120, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 160, 90),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += BtnExport_Click;

            pnlFilter.Controls.AddRange(new Control[] { lblFrom, dtpFrom, lblTo, dtpTo, btnFilter, btnRefresh, btnExport });

            // Expenses grid
            var lblGrid = new Label
            {
                Text = "Recent Expenses",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(20, 222)
            };

            dgvExpenses = new DataGridView
            {
                Location = new Point(20, 248),
                Size = new Size(600, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = ThemeManager.Surface,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            dgvExpenses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(108, 99, 255);
            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 20, 60);
            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvExpenses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvExpenses.EnableHeadersVisualStyles = false;

            // Edit/Delete buttons
            var pnlActions = new Panel { Location = new Point(20, 555), Size = new Size(600, 40) };
            btnEdit = new Button
            {
                Text = "✏️ Edit",
                Location = new Point(0, 5),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 120, 200),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += (s, e) => OpenAddEdit(GetSelectedExpense());

            btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Location = new Point(110, 5),
                Size = new Size(100, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            pnlActions.Controls.AddRange(new Control[] { btnEdit, btnDelete });

            // Budget panel (right side)
            var lblBudgets = new Label
            {
                Text = "Budget Status",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(640, 222)
            };
            dgvBudgets = new DataGridView
            {
                Location = new Point(640, 248),
                Size = new Size(320, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = ThemeManager.Surface,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            dgvBudgets.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 20, 60);
            dgvBudgets.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBudgets.EnableHeadersVisualStyles = false;

            pnlMain.Controls.AddRange(new Control[] {
                pnlCards, lblBudgetAlert, pnlFilter,
                lblGrid, dgvExpenses, pnlActions,
                lblBudgets, dgvBudgets
            });

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);
        }

        private Button SidebarButton(string text, int y)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(10, y),
                Size = new Size(180, 38),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 50, 110);
            return btn;
        }

        private Label StatCard(Panel parent, string title, string value, int x, Color accent)
        {
            var card = new Panel
            {
                Location = new Point(x, 0),
                Size = new Size(225, 100),
                BackColor = ThemeManager.Card,
                Cursor = Cursors.Default
            };

            var accent_bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 4,
                BackColor = accent
            };
            var lblTitle_ = new Label
            {
                Text = title.ToUpper(),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = ThemeManager.SubText,
                AutoSize = false,
                Size = new Size(220, 20),
                Location = new Point(12, 18),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = false,
                Size = new Size(200, 45),
                Location = new Point(12, 42),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.AddRange(new Control[] { accent_bar, lblTitle_, lblVal });
            parent.Controls.Add(card);
            return lblVal;
        }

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
        }

        private void LoadExpenses()
        {
            var expenses = _expRepo.GetByUserAndDateRange(
                UserSession.UserId,
                dtpFrom.Value, dtpTo.Value);

            dgvExpenses.DataSource = expenses.Select(e => new
            {
                ID = e.ExpenseId,
                Date = e.ExpenseDate.ToString("MMM dd, yyyy"),
                Category = e.CategoryName,
                Amount = "₱" + e.Amount.ToString("N2"),
                Description = e.Description
            }).ToList();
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
                Status = b.IsExceeded ? "⚠️ Over!" : "✅ OK"
            }).ToList();

            // Color exceeded rows
            foreach (DataGridViewRow row in dgvBudgets.Rows)
            {
                if (row.Cells["Status"].Value?.ToString().Contains("Over") == true)
                    row.DefaultCellStyle.BackColor = Color.FromArgb(80, 200, 50, 50);
            }

            int exceeded = budgets.Count(b => b.IsExceeded);
            lblBudgetAlert.Text = exceeded > 0
                ? $"⚠️ Warning: {exceeded} budget(s) exceeded this month!"
                : "";
        }

        private Expense GetSelectedExpense()
        {
            if (dgvExpenses.SelectedRows.Count == 0) return null;
            var row = dgvExpenses.SelectedRows[0];
            int id = (int)row.Cells["ID"].Value;
            var all = _expRepo.GetByUserAndDateRange(UserSession.UserId, dtpFrom.Value, dtpTo.Value);
            return all.FirstOrDefault(e => e.ExpenseId == id);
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
            if (expense == null) { MessageBox.Show("Select an expense first."); return; }

            var result = MessageBox.Show($"Delete ₱{expense.Amount:N2} on {expense.ExpenseDate:MMM dd}?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                _expRepo.Delete(expense.ExpenseId);
                LoadDashboard();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            var now = DateTime.Today;
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files|*.xlsx";
                sfd.FileName = $"Expenses_{now:MMM_yyyy}";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _reportSvc.ExportToExcel(UserSession.UserId, now.Month, now.Year, sfd.FileName);
                    MessageBox.Show("Exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
