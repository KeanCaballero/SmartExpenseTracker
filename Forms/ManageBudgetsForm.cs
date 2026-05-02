using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Forms
{
    public class ManageBudgetsForm : Form
    {
        private readonly int _userId;
        private readonly BudgetRepository _budgetRepo = new BudgetRepository();
        private readonly CategoryRepository _catRepo = new CategoryRepository();
        private DataGridView dgvBudgets;
        private ComboBox cmbCategory;
        private TextBox txtLimit;
        private Button btnSave, btnDelete;
        private NumericUpDown nudMonth, nudYear;

        public ManageBudgetsForm(int userId)
        {
            _userId = userId;
            InitializeComponent();
            LoadCategories();
            LoadBudgets();
        }

        private void InitializeComponent()
        {
            this.Text = "Manage Budgets";
            this.Size = new Size(650, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeManager.Background;

            var lblTitle = new Label
            {
                Text = "📋 Budget Management",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 99, 255),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            // Month/Year selector
            var lblPeriod = new Label { Text = "Period:", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(20, 60) };
            nudMonth = new NumericUpDown { Location = new Point(70, 57), Size = new Size(55, 28), Minimum = 1, Maximum = 12, Value = DateTime.Today.Month };
            var lblSlash = new Label { Text = "/", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(130, 60) };
            nudYear = new NumericUpDown { Location = new Point(145, 57), Size = new Size(75, 28), Minimum = 2020, Maximum = 2100, Value = DateTime.Today.Year };
            var btnLoad = new Button
            {
                Text = "Load",
                Location = new Point(230, 57),
                Size = new Size(70, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.Click += (s, e) => LoadBudgets();

            // Budget list
            dgvBudgets = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(590, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = ThemeManager.Surface,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            dgvBudgets.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 20, 60);
            dgvBudgets.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBudgets.EnableHeadersVisualStyles = false;

            // Add/Edit section
            var lblAdd = new Label
            {
                Text = "Set Budget Limit",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(20, 320)
            };

            var lblCat = new Label { Text = "Category:", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(20, 350) };
            cmbCategory = new ComboBox
            {
                Location = new Point(90, 347),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor
            };

            var lblLim = new Label { Text = "Limit (₱):", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(300, 350) };
            txtLimit = new TextBox
            {
                Location = new Point(370, 347),
                Size = new Size(120, 28),
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSave = new Button
            {
                Text = "💾 Save",
                Location = new Point(20, 395),
                Size = new Size(120, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Location = new Point(155, 395),
                Size = new Size(120, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            this.Controls.AddRange(new Control[] {
                lblTitle, lblPeriod, nudMonth, lblSlash, nudYear, btnLoad,
                dgvBudgets, lblAdd, lblCat, cmbCategory, lblLim, txtLimit,
                btnSave, btnDelete
            });
        }

        private void LoadCategories()
        {
            var cats = _catRepo.GetForUser(_userId);
            cmbCategory.DataSource = cats;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "CategoryId";
        }

        private void LoadBudgets()
        {
            var budgets = _budgetRepo.GetBudgetsWithSpending(_userId, (int)nudMonth.Value, (int)nudYear.Value);
            dgvBudgets.DataSource = budgets.Select(b => new
            {
                ID = b.BudgetId,
                Category = b.CategoryName,
                Limit = b.AmountLimit,
                Spent = b.AmountSpent,
                Remaining = b.AmountLimit - b.AmountSpent,
                Status = b.IsExceeded ? "⚠️ Exceeded" : "✅ OK"
            }).ToList();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedItem == null || !decimal.TryParse(txtLimit.Text, out decimal limit) || limit <= 0)
            {
                MessageBox.Show("Please select a category and enter a valid limit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cat = (Models.Category)cmbCategory.SelectedItem;
            var budget = new Budget
            {
                UserId = _userId,
                CategoryId = cat.CategoryId,
                AmountLimit = limit,
                Month = (int)nudMonth.Value,
                Year = (int)nudYear.Value
            };
            _budgetRepo.Upsert(budget);
            txtLimit.Clear();
            LoadBudgets();
            MessageBox.Show("Budget saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBudgets.SelectedRows.Count == 0) { MessageBox.Show("Select a budget first."); return; }
            int bid = (int)dgvBudgets.SelectedRows[0].Cells["ID"].Value;
            _budgetRepo.Delete(bid);
            LoadBudgets();
        }
    }
}
