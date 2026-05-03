using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SmartExpenseTracker.Data;
using SmartExpenseTracker.Helpers;

namespace SmartExpenseTracker.Forms
{
    [System.ComponentModel.DesignerCategory("")]
    public class SavingsGoalsForm : Form
    {
        private readonly SavingsGoalRepository _repo = new SavingsGoalRepository();
        private List<SavingsGoal> _goals = new List<SavingsGoal>();
        private Panel pnlGoals;
        private Label lblSummary;

        public SavingsGoalsForm() { InitializeComponent(); LoadGoals(); }

        private void InitializeComponent()
        {
            this.Text = "Savings Goals"; this.Size = new Size(560, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ThemeManager.Background; this.MinimumSize = new Size(480, 400);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = ThemeManager.SidebarBg };
            pnlHeader.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var br = new SolidBrush(Color.White))
                    e.Graphics.DrawString("Savings Goals", new Font("Segoe UI", 14, FontStyle.Bold), br, new PointF(20, 14));
            };
            lblSummary = new Label { Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(120, 120, 180), AutoSize = true, Location = new Point(20, 42), BackColor = Color.Transparent };
            pnlHeader.Controls.Add(lblSummary);

            var pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = ThemeManager.Background, Padding = new Padding(16, 8, 16, 8) };
            var btnAdd = new Button { Text = "+ New Goal", Size = new Size(116, 32), Dock = DockStyle.Left, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnAdd, ThemeManager.BtnStyle.Primary);
            btnAdd.Click += BtnAddGoal_Click;
            pnlToolbar.Controls.Add(btnAdd);

            pnlGoals = new Panel { Dock = DockStyle.Fill, BackColor = ThemeManager.Background, AutoScroll = true, Padding = new Padding(16, 8, 16, 16) };
            this.Controls.Add(pnlGoals);
            this.Controls.Add(pnlToolbar);
            this.Controls.Add(pnlHeader);
        }

        private void LoadGoals()
        {
            _goals = _repo.GetForUser(UserSession.UserId);
            RebuildCards();
            decimal totalSaved = 0, totalTarget = 0; int onTrack = 0;
            foreach (var g in _goals) { totalSaved += g.Saved; totalTarget += g.Target; if (g.Percent >= 0.5m) onTrack++; }
            lblSummary.Text = _goals.Count > 0
                ? string.Format("{0} goals  \u2022  \u20b1{1} saved of \u20b1{2}  \u2022  {3} on track",
                    _goals.Count, totalSaved.ToString("N2"), totalTarget.ToString("N2"), onTrack)
                : "No goals yet \u2014 add one to start saving!";
        }

        private void RebuildCards()
        {
            pnlGoals.Controls.Clear();
            if (_goals.Count == 0)
            {
                pnlGoals.Controls.Add(new Label { Text = "No savings goals yet.\nClick '+ New Goal' to add your first one.", Font = new Font("Segoe UI", 11), ForeColor = ThemeManager.SubText, TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill });
                return;
            }
            int y = 8;
            foreach (var goal in _goals)
            {
                var card = BuildGoalCard(goal);
                card.Location = new Point(0, y); card.Width = pnlGoals.ClientSize.Width - 4;
                card.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                pnlGoals.Controls.Add(card); y += card.Height + 10;
            }
            pnlGoals.Resize += (s, e) => { foreach (Control c in pnlGoals.Controls) c.Width = pnlGoals.ClientSize.Width - 4; };
        }

        private Panel BuildGoalCard(SavingsGoal goal)
        {
            var card = new Panel { Height = 120, BackColor = ThemeManager.Card };
            card.Paint += (s, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(ThemeManager.BorderColor, 1))
                using (var path = ThemeManager.RoundedRect(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 10))
                    g.DrawPath(pen, path);
                using (var br = new SolidBrush(ThemeManager.TextColor))
                    g.DrawString(goal.Name, new Font("Segoe UI", 11, FontStyle.Bold), br, new PointF(16, 12));
                using (var br = new SolidBrush(ThemeManager.SubText))
                    g.DrawString("\u20b1" + goal.Saved.ToString("N2") + " saved of \u20b1" + goal.Target.ToString("N2"),
                        new Font("Segoe UI", 8.5f), br, new PointF(16, 34));
                if (goal.Deadline.HasValue)
                {
                    int days = (int)(goal.Deadline.Value - DateTime.Today).TotalDays;
                    string dueText = days > 0 ? days + " days left" : days == 0 ? "Due today!" : "Overdue!";
                    Color dueColor = days > 30 ? ThemeManager.SubText : days > 0 ? ThemeManager.Warning : ThemeManager.Danger;
                    var sz = g.MeasureString(dueText, new Font("Segoe UI", 8.5f));
                    using (var br = new SolidBrush(dueColor))
                        g.DrawString(dueText, new Font("Segoe UI", 8.5f), br, new PointF(card.Width - sz.Width - 16, 34));
                }
                int barX = 16, barY = 60, barW = card.Width - 32, barH = 12;
                using (var br = new SolidBrush(ThemeManager.Hover)) g.FillRectangle(br, barX, barY, barW, barH);

                // Use decimal throughout — no decimal*float mixing
                decimal pct = goal.Percent > 1m ? 1m : (goal.Percent < 0m ? 0m : goal.Percent);
                Color fillC = pct >= 1m ? ThemeManager.Success : pct >= 0.75m ? ThemeManager.Warning : ThemeManager.Accent;
                int fillW = (int)((decimal)barW * pct);   // decimal * decimal = decimal, safe cast to int
                if (fillW > 0) using (var br = new SolidBrush(fillC)) g.FillRectangle(br, new Rectangle(barX, barY, fillW, barH));

                string pctText = ((int)(pct * 100m)).ToString() + "%";
                using (var br = new SolidBrush(fillC)) g.DrawString(pctText, new Font("Segoe UI", 8.5f, FontStyle.Bold), br, new PointF(barX, barY + barH + 4));
                string status = pct >= 1m ? "Completed!" : pct >= 0.75m ? "Almost there!" : pct >= 0.5m ? "On track" : "Just started";
                var statusSz = g.MeasureString(status, new Font("Segoe UI", 8f));
                using (var br = new SolidBrush(fillC)) g.DrawString(status, new Font("Segoe UI", 8f), br, new PointF(card.Width - statusSz.Width - 16, barY + barH + 4));
            };

            var btnDeposit = new Button { Text = "+ Add Savings", Size = new Size(106, 26), Location = new Point(card.Width - 228, 88), Anchor = AnchorStyles.Right | AnchorStyles.Bottom, Font = new Font("Segoe UI", 8.5f), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnDeposit, ThemeManager.BtnStyle.Success);
            // Use a simple custom dialog instead of Microsoft.VisualBasic.Interaction.InputBox
            btnDeposit.Click += (s, e) => {
                using (var dlg = new AmountInputDialog("Add to: " + goal.Name, "How much are you adding?"))
                {
                    if (dlg.ShowDialog() == DialogResult.OK && dlg.Amount > 0)
                    { _repo.UpdateSaved(goal.GoalId, goal.Saved + dlg.Amount); LoadGoals(); }
                }
            };

            var btnDel = new Button { Text = "Delete", Size = new Size(72, 26), Location = new Point(card.Width - 114, 88), Anchor = AnchorStyles.Right | AnchorStyles.Bottom, Font = new Font("Segoe UI", 8.5f), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnDel, ThemeManager.BtnStyle.Danger);
            btnDel.Click += (s, e) => {
                if (MessageBox.Show("Delete '" + goal.Name + "'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                { _repo.Delete(goal.GoalId); LoadGoals(); }
            };
            card.Controls.AddRange(new Control[] { btnDeposit, btnDel });
            return card;
        }

        private void BtnAddGoal_Click(object sender, EventArgs e)
        {
            using (var dlg = new NewGoalDialog())
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _repo.Add(new SavingsGoal { UserId = UserSession.UserId, Name = dlg.GoalName, Target = dlg.Target, Saved = dlg.InitialSaved, Deadline = dlg.Deadline });
                    LoadGoals();
                }
        }
    }

    // ── Simple amount input dialog (replaces Microsoft.VisualBasic.InputBox) ─
    [System.ComponentModel.DesignerCategory("")]
    internal class AmountInputDialog : Form
    {
        public decimal Amount { get; private set; }
        private TextBox _txt;

        public AmountInputDialog(string title, string prompt)
        {
            this.Text = title; this.Size = new Size(320, 160);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = ThemeManager.Background;

            this.Controls.Add(new Label { Text = prompt, Font = new Font("Segoe UI", 9), ForeColor = ThemeManager.TextColor, AutoSize = false, Size = new Size(276, 22), Location = new Point(16, 14) });
            _txt = new TextBox { Location = new Point(16, 40), Size = new Size(276, 28), Font = new Font("Segoe UI", 10), BackColor = ThemeManager.Surface, ForeColor = ThemeManager.TextColor, BorderStyle = BorderStyle.FixedSingle, Text = "0.00" };
            this.Controls.Add(_txt);

            var btnOk = new Button { Text = "Add", Location = new Point(16, 80), Size = new Size(130, 34), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnOk, ThemeManager.BtnStyle.Success);
            btnOk.Click += (s, e) => {
                if (decimal.TryParse(_txt.Text, out decimal amt) && amt > 0)
                { Amount = amt; DialogResult = DialogResult.OK; Close(); }
                else MessageBox.Show("Please enter a valid amount.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
            var btnCancel = new Button { Text = "Cancel", Location = new Point(162, 80), Size = new Size(130, 34), Font = new Font("Segoe UI", 9.5f), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnCancel, ThemeManager.BtnStyle.Neutral);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.AddRange(new Control[] { btnOk, btnCancel });
            this.AcceptButton = btnOk;
        }
    }

    // ── New Goal Dialog ───────────────────────────────────────────────────────
    [System.ComponentModel.DesignerCategory("")]
    internal class NewGoalDialog : Form
    {
        public string GoalName { get; private set; }
        public decimal Target { get; private set; }
        public decimal InitialSaved { get; private set; }
        public DateTime? Deadline { get; private set; }
        private TextBox _txtName, _txtTarget, _txtSaved;
        private DateTimePicker _dtp;
        private CheckBox _chkDeadline;

        public NewGoalDialog()
        {
            this.Text = "New Savings Goal"; this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.BackColor = ThemeManager.Background;
            int lx = 24, fw = 340;
            AddLbl("Goal Name", lx, 18); _txtName = AddTxt(lx, 36, fw);
            AddLbl("Target Amount (P)", lx, 76); _txtTarget = AddTxt(lx, 94, fw / 2 - 6); _txtTarget.Text = "0.00";
            AddLbl("Already Saved (P)", lx + fw / 2 + 6, 76); _txtSaved = AddTxt(lx + fw / 2 + 6, 94, fw / 2 - 6); _txtSaved.Text = "0.00";
            _chkDeadline = new CheckBox { Text = "Set a deadline", Location = new Point(lx, 134), AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = ThemeManager.TextColor, Cursor = Cursors.Hand };
            _chkDeadline.CheckedChanged += (s, e) => _dtp.Visible = _chkDeadline.Checked;
            this.Controls.Add(_chkDeadline);
            _dtp = new DateTimePicker { Location = new Point(lx, 158), Size = new Size(fw, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(6), Visible = false };
            this.Controls.Add(_dtp);
            var btnSave = new Button { Text = "Create Goal", Location = new Point(lx, 210), Size = new Size(fw / 2 - 6, 40), Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnSave, ThemeManager.BtnStyle.Primary); btnSave.Click += BtnSave_Click;
            var btnCancel = new Button { Text = "Cancel", Location = new Point(lx + fw / 2 + 6, 210), Size = new Size(fw / 2 - 6, 40), Font = new Font("Segoe UI", 10), Cursor = Cursors.Hand };
            ThemeManager.StyleBtn(btnCancel, ThemeManager.BtnStyle.Neutral); btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.AddRange(new Control[] { btnSave, btnCancel }); this.AcceptButton = btnSave;
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text)) { MessageBox.Show("Enter a goal name."); return; }
            if (!decimal.TryParse(_txtTarget.Text, out decimal target) || target <= 0) { MessageBox.Show("Enter a valid target amount."); return; }
            decimal.TryParse(_txtSaved.Text, out decimal saved);
            GoalName = _txtName.Text.Trim(); Target = target; InitialSaved = saved;
            Deadline = _chkDeadline.Checked ? _dtp.Value : (DateTime?)null;
            DialogResult = DialogResult.OK; Close();
        }
        private void AddLbl(string text, int x, int y) => this.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = ThemeManager.SubText, AutoSize = true, Location = new Point(x, y) });
        private TextBox AddTxt(int x, int y, int w) { var tb = new TextBox { Location = new Point(x, y), Size = new Size(w, 28), Font = new Font("Segoe UI", 10), BackColor = ThemeManager.Surface, ForeColor = ThemeManager.TextColor, BorderStyle = BorderStyle.FixedSingle }; this.Controls.Add(tb); return tb; }
    }
}