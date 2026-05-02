using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;

namespace SmartExpenseTracker.Forms
{
    public class ManageCategoriesForm : Form
    {
        private readonly CategoryRepository _repo = new CategoryRepository();
        private DataGridView dgv;
        private TextBox txtName;
        private Button btnAdd, btnDelete;

        public ManageCategoriesForm()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void InitializeComponent()
        {
            this.Text = "Manage Categories";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeManager.Background;

            var lblTitle = new Label
            {
                Text = "🏷️ Categories",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(108, 99, 255),
                AutoSize = true,
                Location = new Point(20, 15)
            };

            dgv = new DataGridView
            {
                Location = new Point(20, 60),
                Size = new Size(440, 260),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = ThemeManager.Surface,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(28, 20, 60);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;

            var lblNew = new Label { Text = "New Category Name:", ForeColor = ThemeManager.TextColor, AutoSize = true, Location = new Point(20, 340) };
            txtName = new TextBox
            {
                Location = new Point(20, 360),
                Size = new Size(260, 30),
                BackColor = ThemeManager.Surface,
                ForeColor = ThemeManager.TextColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            btnAdd = new Button
            {
                Text = "➕ Add",
                Location = new Point(290, 358),
                Size = new Size(80, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(108, 99, 255),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) return;
                bool isAdmin = UserSession.IsAdmin;
                _repo.Add(txtName.Text.Trim(), isAdmin ? (int?)null : UserSession.UserId);
                txtName.Clear();
                LoadCategories();
            };

            btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Location = new Point(380, 358),
                Size = new Size(80, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += (s, e) =>
            {
                if (dgv.SelectedRows.Count == 0) return;
                int id = (int)dgv.SelectedRows[0].Cells["ID"].Value;
                if (MessageBox.Show("Delete category? This may affect existing expenses.", "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(id);
                    LoadCategories();
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, dgv, lblNew, txtName, btnAdd, btnDelete });
        }

        private void LoadCategories()
        {
            var cats = UserSession.IsAdmin ? _repo.GetAll() : _repo.GetForUser(UserSession.UserId);
            dgv.DataSource = cats.Select(c => new
            {
                ID = c.CategoryId,
                Name = c.Name,
                Scope = c.UserId == null ? "Global" : "Personal"
            }).ToList();
        }
    }
}
