using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Forms
{
    public class AddEditExpenseForm : Form
    {
        private readonly Expense _existing;
        private readonly ExpenseRepository _expRepo = new ExpenseRepository();
        private readonly CategoryRepository _catRepo = new CategoryRepository();

        private ComboBox cmbCategory;
        private TextBox txtAmount, txtDescription;
        private DateTimePicker dtpDate;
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
            this.Size = new Size(440, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = ThemeManager.Background;

            var lblTitle = new Label
            {
                Text = _existing == null ? "➕ Add Expense" : "✏️ Edit Expense",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 99, 255),
                AutoSize = true,
                Location = new Point(30, 20)
            };

            MakeLabel("Category", 70, out var l1);
            cmbCategory = new ComboBox
            {
                Location = new Point(30, 92),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor
            };

            MakeLabel("Amount (₱)", 135, out var l2);
            txtAmount = MakeTextBox(157);

            MakeLabel("Description (optional)", 200, out var l3);
            txtDescription = MakeTextBox(222);

            MakeLabel("Date", 265, out var l4);
            dtpDate = new DateTimePicker
            {
                Location = new Point(30, 287),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(220, 60, 60),
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(30, 330)
            };

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(30, 350),
                Size = new Size(175, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(225, 350),
                Size = new Size(175, 40),
                Font = new Font("Segoe UI", 10),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, l1, cmbCategory, l2, txtAmount,
                l3, txtDescription, l4, dtpDate,
                lblError, btnSave, btnCancel
            });

            this.AcceptButton = btnSave;
        }

        private void MakeLabel(string text, int y, out Label lbl)
        {
            lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = ThemeManager.TextColor,
                AutoSize = true,
                Location = new Point(30, y)
            };
        }

        private TextBox MakeTextBox(int y)
        {
            return new TextBox
            {
                Location = new Point(30, y),
                Size = new Size(370, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void LoadCategories()
        {
            var categories = _catRepo.GetForUser(UserSession.UserId);
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "CategoryId";
        }

        private void PopulateFields()
        {
            txtAmount.Text = _existing.Amount.ToString("F2");
            txtDescription.Text = _existing.Description;
            dtpDate.Value = _existing.ExpenseDate;
            // Select correct category
            for (int i = 0; i < cmbCategory.Items.Count; i++)
            {
                if (((Category)cmbCategory.Items[i]).CategoryId == _existing.CategoryId)
                {
                    cmbCategory.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (cmbCategory.SelectedItem == null)
            {
                lblError.Text = "Please select a category.";
                return;
            }
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                lblError.Text = "Please enter a valid amount.";
                return;
            }

            var cat = (Category)cmbCategory.SelectedItem;
            var expense = new Expense
            {
                ExpenseId = _existing?.ExpenseId ?? 0,
                UserId = UserSession.UserId,
                CategoryId = cat.CategoryId,
                Amount = amount,
                Description = txtDescription.Text.Trim(),
                ExpenseDate = dtpDate.Value
            };

            bool ok = _existing == null ? _expRepo.Add(expense) : _expRepo.Update(expense);
            if (ok)
            {
                Saved = true;
                this.Close();
            }
            else
            {
                lblError.Text = "Failed to save. Try again.";
            }
        }
    }
}
