using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;

namespace SmartExpenseTracker.Forms
{
    [System.ComponentModel.DesignerCategory("")]
    public class AdminDashboard : Form
    {
        private readonly UserRepository _userRepo = new UserRepository();
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();

        private DataGridView dgvUsers, dgvAllExpenses;
        private Label lblTotalUsers, lblTotalExpenses, lblAvgSpend;

        public AdminDashboard()
        {
            this.SuspendLayout();
            InitializeComponent();
            this.ResumeLayout(false);
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "SmartExpense — Admin Dashboard";
            this.Size = new Size(1160, 720);
            this.MinimumSize = new Size(960, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ThemeManager.Background;

            // ── Sidebar ───────────────────────────────────────────────────────
            var pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 215,
                BackColor = ThemeManager.SidebarBg
            };
            pnlSidebar.Paint += (s, e) => DrawSidebar(e.Graphics, pnlSidebar);

            var btnManageCats = new Button
            {
                Text = "  🏷   Manage Categories",
                Location = new Point(8, 190),
                Size = new Size(199, 40),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(155, 155, 210),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnManageCats.FlatAppearance.BorderSize = 0;
            btnManageCats.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 255, 255, 255);
            btnManageCats.Click += (s, e) => { new ManageCategoriesForm().ShowDialog(); LoadData(); };

            var btnRefreshSide = new Button
            {
                Text = "  ↺  Refresh",
                Location = new Point(8, 234),
                Size = new Size(199, 40),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(155, 155, 210),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnRefreshSide.FlatAppearance.BorderSize = 0;
            btnRefreshSide.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 255, 255, 255);
            btnRefreshSide.Click += (s, e) => LoadData();

            var btnLogout = new Button
            {
                Text = "  🚪  Logout",
                Location = new Point(8, pnlSidebar.Height - 50),
                Size = new Size(199, 40),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                FlatStyle = FlatStyle.Flat,
                ForeColor = ThemeManager.Danger,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(25, ThemeManager.Danger.R, ThemeManager.Danger.G, ThemeManager.Danger.B);
            btnLogout.Click += (s, e) => { UserSession.Logout(); this.Close(); };
            pnlSidebar.Resize += (s, e) => btnLogout.Location = new Point(8, pnlSidebar.Height - 50);

            pnlSidebar.Controls.AddRange(new Control[] { btnManageCats, btnRefreshSide, btnLogout });

            // ── Main panel ────────────────────────────────────────────────────
            var pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.Background,
                Padding = new Padding(22, 16, 22, 16)
            };

            // ── Topbar ────────────────────────────────────────────────────────
            var pnlTopbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.Transparent
            };
            var lblTitle = new Label
            {
                Text = "Admin Dashboard",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(0, 6)
            };
            var lblSub = new Label
            {
                Text = "Manage users, view all expenses",
                Font = new Font("Segoe UI", 9),
                ForeColor = ThemeManager.SubText,
                AutoSize = true,
                Location = new Point(1, 33)
            };
            pnlTopbar.Controls.AddRange(new Control[] { lblTitle, lblSub });

            // ── Stat cards ────────────────────────────────────────────────────
            var pnlStats = new Panel
            {
                Dock = DockStyle.Top,
                Height = 108,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 8)
            };
            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            lblTotalUsers = BuildStatCard(tbl, 0, "TOTAL USERS", "0", ThemeManager.Accent);
            lblTotalExpenses = BuildStatCard(tbl, 1, "TOTAL EXPENSES", "₱0", ThemeManager.Success);
            lblAvgSpend = BuildStatCard(tbl, 2, "AVG SPEND / USER", "₱0", ThemeManager.Warning);
            pnlStats.Controls.Add(tbl);

            // ── Two-column grid area using TableLayoutPanel ───────────────────
            // TableLayoutPanel ensures both columns always fit within the form
            var pnlGridArea = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            var gridLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,   // label row, grid row, button row
                BackColor = Color.Transparent,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32f));   // labels
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));   // grids
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f));   // buttons

            // Row 0 — Section labels
            var lblUsers = new Label
            {
                Text = "User Management",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var lblExp = new Label
            {
                Text = "All Expenses",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };

            // Row 1 — DataGridViews
            dgvUsers = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 8, 0) };
            ThemeManager.StyleGrid(dgvUsers);

            dgvAllExpenses = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 0) };
            ThemeManager.StyleGrid(dgvAllExpenses);

            // Row 2 — Action buttons
            var pnlBtn1 = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0, 8, 8, 0) };
            var btnToggle = new Button
            {
                Text = "Toggle Active / Disabled",
                Dock = DockStyle.Left,
                Width = 215,
                Height = 36,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnToggle, ThemeManager.BtnStyle.Ghost);
            btnToggle.Click += BtnToggleActive_Click;
            pnlBtn1.Controls.Add(btnToggle);

            var pnlBtn2 = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(8, 8, 0, 0) };
            var btnDelExp = new Button
            {
                Text = "Delete Selected Expense",
                Dock = DockStyle.Left,
                Width = 215,
                Height = 36,
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnDelExp, ThemeManager.BtnStyle.Danger);
            btnDelExp.Click += BtnDeleteExpense_Click;
            pnlBtn2.Controls.Add(btnDelExp);

            // Assemble grid layout
            gridLayout.Controls.Add(lblUsers, 0, 0);
            gridLayout.Controls.Add(lblExp, 1, 0);
            gridLayout.Controls.Add(dgvUsers, 0, 1);
            gridLayout.Controls.Add(dgvAllExpenses, 1, 1);
            gridLayout.Controls.Add(pnlBtn1, 0, 2);
            gridLayout.Controls.Add(pnlBtn2, 1, 2);

            pnlGridArea.Controls.Add(gridLayout);

            // ── Assembly: Fill first, Top panels in reverse visual order ─────
            pnlMain.Controls.Add(pnlGridArea);  // Fill → added first
            pnlMain.Controls.Add(pnlStats);     // Top
            pnlMain.Controls.Add(pnlTopbar);    // Top → added last, appears at very top

            // Add main first (Fill), sidebar second (Left) — correct docking order
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);
        }

        // ── Sidebar paint ─────────────────────────────────────────────────────
        private void DrawSidebar(Graphics g, Panel p)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Logo icon
            var iconR = new Rectangle(16, 22, 36, 36);
            using (var br = new SolidBrush(ThemeManager.Accent))
            using (var path = ThemeManager.RoundedRect(iconR, 10))
                g.FillPath(br, path);
            using (var br = new SolidBrush(Color.White))
                g.DrawString("$", new Font("Segoe UI Semibold", 14), br, new PointF(23, 26));

            using (var br = new SolidBrush(Color.White))
                g.DrawString("SmartExpense", new Font("Segoe UI Semibold", 11), br, new PointF(60, 24));
            using (var br = new SolidBrush(Color.FromArgb(80, 80, 130)))
                g.DrawString("Admin Panel", new Font("Segoe UI", 8), br, new PointF(62, 42));

            // Divider
            using (var pen = new Pen(Color.FromArgb(35, 255, 255, 255)))
                g.DrawLine(pen, 16, 72, p.Width - 16, 72);

            // Admin user card
            var cardR = new Rectangle(12, 82, p.Width - 24, 72);
            using (var br = new SolidBrush(Color.FromArgb(25, ThemeManager.Accent.R, ThemeManager.Accent.G, ThemeManager.Accent.B)))
            using (var path = ThemeManager.RoundedRect(cardR, 10))
                g.FillPath(br, path);

            var av = new Rectangle(22, 94, 38, 38);
            using (var br = new LinearGradientBrush(av, ThemeManager.Accent, Color.FromArgb(255, 101, 132), 135f))
                g.FillEllipse(br, av);
            using (var br = new SolidBrush(Color.White))
                g.DrawString("A", new Font("Segoe UI Semibold", 14), br, new PointF(32, 98));

            string name = UserSession.FullName ?? "Admin";
            using (var br = new SolidBrush(Color.White))
                g.DrawString(name.Length > 14 ? name.Substring(0, 14) + "…" : name,
                    new Font("Segoe UI", 9.5f, FontStyle.Bold), br, new PointF(68, 96));
            using (var br = new SolidBrush(Color.FromArgb(110, 110, 170)))
                g.DrawString("Administrator", new Font("Segoe UI", 8), br, new PointF(68, 114));

            // Section label
            using (var br = new SolidBrush(Color.FromArgb(70, 70, 120)))
                g.DrawString("ACTIONS", new Font("Segoe UI", 7.5f, FontStyle.Bold), br, new PointF(20, 168));
        }

        // ── Stat card builder ─────────────────────────────────────────────────
        private Label BuildStatCard(TableLayoutPanel tbl, int col,
                                    string title, string value, Color accent)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ThemeManager.Card,
                Margin = new Padding(0, 0, col < 2 ? 12 : 0, 0)
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(ThemeManager.BorderColor, 1))
                using (var path = ThemeManager.RoundedRect(
                    new Rectangle(0, 0, card.Width - 1, card.Height - 1), 10))
                    g.DrawPath(pen, path);
                using (var br = new SolidBrush(accent))
                    g.FillRectangle(br, 0, 12, 3, card.Height - 24);
            };

            var lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = ThemeManager.SubText,
                AutoSize = false,
                Size = new Size(250, 18),
                Location = new Point(14, 12),
                BackColor = Color.Transparent
            };
            var lblV = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = false,
                Size = new Size(250, 42),
                Location = new Point(14, 32),
                BackColor = Color.Transparent
            };
            card.Controls.AddRange(new Control[] { lblT, lblV });
            tbl.Controls.Add(card, col, 0);
            return lblV;
        }

        // ── Data loading (unchanged) ──────────────────────────────────────────
        private void LoadData()
        {
            var users = _userRepo.GetAllUsers();
            var expenses = _expRepo.GetAllExpenses();

            lblTotalUsers.Text = users.Count.ToString();
            lblTotalExpenses.Text = "₱" + expenses.Sum(e => e.Amount).ToString("N2");
            lblAvgSpend.Text = users.Count > 0
                ? "₱" + (expenses.Sum(e => e.Amount) / users.Count).ToString("N2")
                : "₱0.00";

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

            // Highlight disabled users
            foreach (DataGridViewRow row in dgvUsers.Rows)
                if (row.Cells["Status"].Value?.ToString() == "Disabled")
                    row.DefaultCellStyle.ForeColor = ThemeManager.Danger;
        }

        private void BtnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            { MessageBox.Show("Select a user first."); return; }

            int uid = (int)dgvUsers.SelectedRows[0].Cells["ID"].Value;
            string status = dgvUsers.SelectedRows[0].Cells["Status"].Value?.ToString();
            if (uid == UserSession.UserId)
            { MessageBox.Show("Cannot disable yourself."); return; }

            _userRepo.SetActiveStatus(uid, status == "Disabled");
            LoadData();
        }

        private void BtnDeleteExpense_Click(object sender, EventArgs e)
        {
            if (dgvAllExpenses.SelectedRows.Count == 0)
            { MessageBox.Show("Select an expense first."); return; }

            int eid = (int)dgvAllExpenses.SelectedRows[0].Cells["ID"].Value;
            if (MessageBox.Show("Delete this expense?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                new ExpenseRepository().Delete(eid);
                LoadData();
            }
        }
    }
}