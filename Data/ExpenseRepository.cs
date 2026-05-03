using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Data
{
    public class ExpenseRepository
    {
        // ── Get by user + month ───────────────────────────────────────────────
        public List<Expense> GetByUserAndMonth(int userId, int month, int year)
        {
            var list = new List<Expense>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT e.*, c.name AS category_name
                               FROM expenses e
                               JOIN categories c ON e.category_id = c.category_id
                               WHERE e.user_id = @userId
                                 AND MONTH(e.expense_date) = @month
                                 AND YEAR(e.expense_date)  = @year
                               ORDER BY e.expense_date DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapExpense(r));
                }
            }
            return list;
        }

        // ── Get by user + date range ──────────────────────────────────────────
        public List<Expense> GetByUserAndDateRange(int userId, DateTime from, DateTime to)
        {
            var list = new List<Expense>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT e.*, c.name AS category_name
                               FROM expenses e
                               JOIN categories c ON e.category_id = c.category_id
                               WHERE e.user_id = @userId
                                 AND e.expense_date BETWEEN @from AND @to
                               ORDER BY e.expense_date DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@from", from.Date);
                    cmd.Parameters.AddWithValue("@to", to.Date);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(MapExpense(r));
                }
            }
            return list;
        }

        // ── Get all (admin) ───────────────────────────────────────────────────
        public List<Expense> GetAllExpenses()
        {
            var list = new List<Expense>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT e.*, c.name AS category_name
                               FROM expenses e
                               JOIN categories c ON e.category_id = c.category_id
                               ORDER BY e.expense_date DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapExpense(r));
            }
            return list;
        }

        // ── Add ───────────────────────────────────────────────────────────────
        public bool Add(Expense expense)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO expenses
                               (user_id, category_id, amount, description,
                                expense_date, is_recurring, recurrence_type)
                               VALUES
                               (@uid, @cid, @amt, @desc,
                                @date, @isRec, @recType)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", expense.UserId);
                    cmd.Parameters.AddWithValue("@cid", expense.CategoryId);
                    cmd.Parameters.AddWithValue("@amt", expense.Amount);
                    cmd.Parameters.AddWithValue("@desc", expense.Description ?? "");
                    cmd.Parameters.AddWithValue("@date", expense.ExpenseDate.Date);
                    cmd.Parameters.AddWithValue("@isRec", expense.IsRecurring ? 1 : 0);
                    cmd.Parameters.AddWithValue("@recType", expense.IsRecurring
                        ? (object)expense.RecurrenceType : DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ── Update ────────────────────────────────────────────────────────────
        public bool Update(Expense expense)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE expenses
                               SET category_id     = @cid,
                                   amount          = @amt,
                                   description     = @desc,
                                   expense_date    = @date,
                                   is_recurring    = @isRec,
                                   recurrence_type = @recType
                               WHERE expense_id = @id
                                 AND user_id    = @uid";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", expense.CategoryId);
                    cmd.Parameters.AddWithValue("@amt", expense.Amount);
                    cmd.Parameters.AddWithValue("@desc", expense.Description ?? "");
                    cmd.Parameters.AddWithValue("@date", expense.ExpenseDate.Date);
                    cmd.Parameters.AddWithValue("@isRec", expense.IsRecurring ? 1 : 0);
                    cmd.Parameters.AddWithValue("@recType", expense.IsRecurring
                        ? (object)expense.RecurrenceType : DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", expense.ExpenseId);
                    cmd.Parameters.AddWithValue("@uid", expense.UserId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ── Delete ────────────────────────────────────────────────────────────
        public bool Delete(int expenseId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM expenses WHERE expense_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", expenseId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ── Map reader row → Expense object ──────────────────────────────────
        private Expense MapExpense(MySqlDataReader r)
        {
            // Helper: safely read a column that may not exist in older DB schemas
            bool HasColumn(string col)
            {
                for (int i = 0; i < r.FieldCount; i++)
                    if (r.GetName(i).Equals(col, StringComparison.OrdinalIgnoreCase))
                        return true;
                return false;
            }

            return new Expense
            {
                ExpenseId = r.GetInt32("expense_id"),
                UserId = r.GetInt32("user_id"),
                CategoryId = r.GetInt32("category_id"),
                CategoryName = r.GetString("category_name"),
                Amount = r.GetDecimal("amount"),
                Description = r.IsDBNull(r.GetOrdinal("description"))
                                ? "" : r.GetString("description"),
                ExpenseDate = r.GetDateTime("expense_date"),
                CreatedAt = r.GetDateTime("created_at"),

                // Recurring columns — safe fallback if DB not yet migrated
                IsRecurring = HasColumn("is_recurring")
                                && !r.IsDBNull(r.GetOrdinal("is_recurring"))
                                && r.GetInt32("is_recurring") == 1,

                RecurrenceType = HasColumn("recurrence_type")
                                 && !r.IsDBNull(r.GetOrdinal("recurrence_type"))
                                 ? r.GetString("recurrence_type")
                                 : null
            };
        }
    }
}