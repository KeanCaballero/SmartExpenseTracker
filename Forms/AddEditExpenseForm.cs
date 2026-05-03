using System;
using System.Drawing;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Forms
{
    [System.ComponentModel.DesignerCategory("")]
    public class AddEditExpenseForm : Form
    {
        private readonly Expense _existing;
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();
        private readonly CategoryRepository _catRepo = new CategoryRepository();

        private ComboBox cmbCategory, cmbRecurrence;
        private TextBox txtAmount, txtDescription;
        private DateTimePicker dtpDate;
        private CheckBox chkRecurring;
        private Button btnSave, btnCancel;
        private Label lblError;

        public bool Saved { get; private set; } = false;

        public AddEditExpenseForm(Expense existing = null)
        {
            _existing = existing;
            InitializeComponent();
            LoadCategories();
            if (_existing != null) PopulateFields();
        }

        private void InitializeComponent()
        {
            this.Text = _existing == null ? "Add Expense" : "Edit Expense";
            this.Size = new Size(440, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ThemeManager.Background;

            var lblTitle = new Label
            {
                Text = _existing == null ? "➕ Add Expense" : "✏ Edit Expense",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = ThemeManager.Accent,
                AutoSize = true,
                Location = new Point(30, 18)
            };

            // Category
            MakeLbl("Category", 62);
            cmbCategory = new ComboBox
            {
                Location = new Point(30, 82),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor
            };

            // Amount
            MakeLbl("Amount (₱)", 122);
            txtAmount = MakeTxt(142);

            // Description
            MakeLbl("Description (optional)", 182);
            txtDescription = MakeTxt(202);

            // Date
            MakeLbl("Date", 242);
            dtpDate = new DateTimePicker
            {
                Location = new Point(30, 262),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
                BackColor = ThemeManager.Surface
            };

            // ── Recurring fields ──────────────────────────────────────────────
            chkRecurring = new CheckBox
            {
                Text = "Mark as Recurring Expense",
                Location = new Point(30, 306),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = ThemeManager.TextColor,
                Cursor = Cursors.Hand
            };
            chkRecurring.CheckedChanged += (s, e) =>
            {
                cmbRecurrence.Visible = chkRecurring.Checked;
            };

            cmbRecurrence = new ComboBox
            {
                Location = new Point(30, 330),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor,
                Visible = false
            };
            cmbRecurrence.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly" });
            cmbRecurrence.SelectedIndex = 2; // Monthly default

            // Error label
            lblError = new Label
            {
                Text = "",
                ForeColor = ThemeManager.Danger,
                Font = new Font("Segoe UI", 9),
                AutoSize = false,
                Size = new Size(370, 18),
                Location = new Point(30, 368)
            };

            // Save / Cancel
            btnSave = new Button
            {
                Text = "Save Expense",
                Location = new Point(30, 390),
                Size = new Size(175, 42),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnSave, ThemeManager.BtnStyle.Primary);
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(225, 390),
                Size = new Size(175, 42),
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            ThemeManager.StyleBtn(btnCancel, ThemeManager.BtnStyle.Neutral);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitle, cmbCategory, txtAmount, txtDescription,
                dtpDate, chkRecurring, cmbRecurrence, lblError, btnSave, btnCancel
            });
            this.AcceptButton = btnSave;
        }

        private void MakeLbl(string text, int y) =>
            this.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = ThemeManager.SubText,
                AutoSize = true,
                Location = new Point(30, y)
            });

        private TextBox MakeTxt(int y) => new TextBox
        {
            Location = new Point(30, y),
            Size = new Size(370, 30),
            Font = new Font("Segoe UI", 10),
            BackColor = ThemeManager.Surface,
            ForeColor = ThemeManager.TextColor,
            BorderStyle = BorderStyle.FixedSingle
        };

        private void LoadCategories()
        {
            var cats = _catRepo.GetForUser(UserSession.UserId);
            cmbCategory.DataSource = cats;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "CategoryId";
        }

        private void PopulateFields()
        {
            txtAmount.Text = _existing.Amount.ToString("F2");
            txtDescription.Text = _existing.Description;
            dtpDate.Value = _existing.ExpenseDate;

            for (int i = 0; i < cmbCategory.Items.Count; i++)
                if (((Category)cmbCategory.Items[i]).CategoryId == _existing.CategoryId)
                { cmbCategory.SelectedIndex = i; break; }

            // Recurring
            if (_existing.IsRecurring)
            {
                chkRecurring.Checked = true;
                cmbRecurrence.Visible = true;
                string rt = _existing.RecurrenceType ?? "monthly";
                cmbRecurrence.SelectedItem = System.Globalization.CultureInfo.CurrentCulture
                    .TextInfo.ToTitleCase(rt);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (cmbCategory.SelectedItem == null)
            { lblError.Text = "Please select a category."; return; }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            { lblError.Text = "Please enter a valid amount."; return; }

            if (chkRecurring.Checked && cmbRecurrence.SelectedItem == null)
            { lblError.Text = "Please select a recurrence type."; return; }

            var cat = (Category)cmbCategory.SelectedItem;
            var expense = new Expense
            {
                ExpenseId = _existing?.ExpenseId ?? 0,
                UserId = UserSession.UserId,
                CategoryId = cat.CategoryId,
                Amount = amount,
                Description = txtDescription.Text.Trim(),
                ExpenseDate = dtpDate.Value,
                IsRecurring = chkRecurring.Checked,
                RecurrenceType = chkRecurring.Checked
                    ? cmbRecurrence.SelectedItem.ToString().ToLower()
                    : null
            };

            bool ok = _existing == null ? _expRepo.Add(expense) : _expRepo.Update(expense);
            if (ok) { Saved = true; this.Close(); }
            else lblError.Text = "Failed to save. Please try again.";
        }
    }
}