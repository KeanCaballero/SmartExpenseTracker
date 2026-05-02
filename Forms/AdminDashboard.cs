using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;

namespace SmartExpenseTracker.Forms
{
    public class AdminDashboard : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();

        private DataGridView dgvUsers, dgvAllExpenses;
        private Label lblTotalUsers, lblTotalExpenses, lblAvgSpend;
        private Button btnToggleActive, btnDeleteExpense, btnLogout;

        public AdminDashboard()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense - Admin Dashboard";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.Background;

            // Header
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(28, 20, 60)
            };
            var lblTitle = new Label
            {
                Text = "🛡️  Admin Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 18)
            };
            btnLogout = new Button
            {
                Text = "Logout",
                Location = new Point(990, 20),
                Size = new Size(80, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(180, 40, 60),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { UserSession.Logout(); this.Close(); };
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnLogout });

            // Stats row
            var pnlStats = new Panel { Location = new Point(20, 90), Size = new Size(1050, 90) };
            lblTotalUsers = AdminStatCard(pnlStats, "Total Users", "0", 0, Color.FromArgb(108, 99, 255));
            lblTotalExpenses = AdminStatCard(pnlStats, "Total Expenses", "₱0", 265, Color.FromArgb(30, 160, 130));
            lblAvgSpend = AdminStatCard(pnlStats, "Avg per User", "₱0", 530, Color.FromArgb(220, 100, 40));

            // Users section
            var lblUsers = new Label
            {
                Text = "User Management",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(20, 200)
            };
            dgvUsers = MakeGrid(new Point(20, 228), new Size(500, 250));
            dgvUsers.SelectionChanged += (s, e) => { };

            btnToggleActive = new Button
            {
                Text = "Toggle Active/Disabled",
                Location = new Point(20, 490),
                Size = new Size(200, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnToggleActive.FlatAppearance.BorderSize = 0;
            btnToggleActive.Click += BtnToggleActive_Click;

            // All Expenses section
            var lblExp = new Label
            {
                Text = "All Expenses",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(545, 200)
            };
            dgvAllExpenses = MakeGrid(new Point(545, 228), new Size(520, 250));

            btnDeleteExpense = new Button
            {
                Text = "🗑️ Delete Selected Expense",
                Location = new Point(545, 490),
                Size = new Size(220, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDeleteExpense.FlatAppearance.BorderSize = 0;
            btnDeleteExpense.Click += BtnDeleteExpense_Click;

            var btnCategories = new Button
            {
                Text = "🏷️ Manage Global Categories",
                Location = new Point(545, 535),
                Size = new Size(220, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 120, 200),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnCategories.FlatAppearance.BorderSize = 0;
            btnCategories.Click += (s, e) => new ManageCategoriesForm().ShowDialog();

            this.Controls.AddRange(new Control[] {
                pnlHeader, pnlStats,
                lblUsers, dgvUsers, btnToggleActive,
                lblExp, dgvAllExpenses, btnDeleteExpense, btnCategories
            });
        }

        private DataGridView MakeGrid(Point loc, Size size)
        {
            var dgv = new DataGridView
            {
                Location = loc,
                Size = size,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = ThemeManager.Surface,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 20, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private Label AdminStatCard(Panel parent, string title, string value, int x, Color accent)
        {
            var card = new Panel { Location = new Point(x, 0), Size = new Size(250, 80), BackColor = ThemeManager.Card };
            var bar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
            var lT = new Label { Text = title.ToUpper(), Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = ThemeManager.SubText, Location = new Point(12, 15), AutoSize = true };
            var lV = new Label { Text = value, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = accent, Location = new Point(12, 35), AutoSize = true };
            card.Controls.AddRange(new Control[] { bar, lT, lV });
            parent.Controls.Add(card);
            return lV;
        }

        private void LoadData()
        {
            var users = _userRepo.GetAllUsers();
            var expenses = _expRepo.GetAllExpenses();

            lblTotalUsers.Text = users.Count.ToString();
            lblTotalExpenses.Text = "₱" + expenses.Sum(e => e.Amount).ToString("N2");
            lblAvgSpend.Text = users.Count > 0
                ? "₱" + (expenses.Sum(e => e.Amount) / users.Count).ToString("N2")
                : "₱0";

            dgvUsers.DataSource = users.Select(u => new
            {
                ID = u.UserId,
                Username = u.Username,
                FullName = u.FullName,
                Role = u.Role,
                Status = u.IsActive ? "Active" : "Disabled",
                Joined = u.CreatedDate.ToString("MMM dd, yyyy")
            }).ToList();

            dgvAllExpenses.DataSource = expenses.Select(e => new
            {
                ID = e.ExpenseId,
                UserID = e.UserId,
                Date = e.ExpenseDate.ToString("MMM dd, yyyy"),
                Category = e.CategoryName,
                Amount = "₱" + e.Amount.ToString("N2"),
                Description = e.Description
            }).ToList();
        }

        private void BtnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0) { MessageBox.Show("Select a user first."); return; }
            int uid = (int)dgvUsers.SelectedRows[0].Cells["ID"].Value;
            string status = dgvUsers.SelectedRows[0].Cells["Status"].Value?.ToString();
            if (uid == UserSession.UserId) { MessageBox.Show("Cannot disable yourself."); return; }
            bool newStatus = status == "Disabled";
            _userRepo.SetActiveStatus(uid, newStatus);
            LoadData();
        }

        private void BtnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dgvAllExpenses.SelectedRows.Count == 0) { MessageBox.Show("Select an expense first."); return; }
            int eid = (int)dgvAllExpenses.SelectedRows[0].Cells["ID"].Value;
            var res = MessageBox.Show("Delete this expense?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (res == DialogResult.Yes)
            {
                new ExpenseRepository().Delete(eid);
                LoadData();
            }
        }
    }
}
