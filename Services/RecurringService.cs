using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Services
{
    /// <summary>
    /// Call ProcessDueExpenses(userId) right after login.
    /// Automatically adds recurring expenses that are due today.
    /// </summary>
    public class RecurringService
    {
        public void ProcessDueExpenses(int userId)
        {
            var due = GetDueRecurring(userId);
            foreach (var exp in due)
            {
                var newExp = new Expense
                {
                    UserId = exp.UserId,
                    CategoryId = exp.CategoryId,
                    Amount = exp.Amount,
                    Description = exp.Description,
                    ExpenseDate = DateTime.Today
                };
                AddExpenseAndUpdateLastDate(newExp, exp.ExpenseId);
            }
        }

        private List<Expense> GetDueRecurring(int userId)
        {
            var list = new List<Expense>();
            using (var conn = Data.Database.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT e.*, c.name AS category_name
                    FROM   expenses e
                    JOIN   categories c ON e.category_id = c.category_id
                    WHERE  e.user_id      = @uid
                      AND  e.is_recurring = 1
                      AND (
                            e.last_added_date IS NULL
                         OR (e.recurrence_type = 'daily'   AND e.last_added_date <  @today)
                         OR (e.recurrence_type = 'weekly'  AND DATEDIFF(@today, e.last_added_date) >= 7)
                         OR (e.recurrence_type = 'monthly' AND (
                               MONTH(e.last_added_date) <> MONTH(@today)
                            OR YEAR(e.last_added_date)  <> YEAR(@today)
                            ))
                      )";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@today", DateTime.Today);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read())
                            list.Add(new Expense
                            {
                                ExpenseId = r.GetInt32("expense_id"),
                                UserId = r.GetInt32("user_id"),
                                CategoryId = r.GetInt32("category_id"),
                                CategoryName = r.GetString("category_name"),
                                Amount = r.GetDecimal("amount"),
                                Description = r.IsDBNull(r.GetOrdinal("description"))
                                               ? "" : r.GetString("description"),
                                ExpenseDate = r.GetDateTime("expense_date")
                            });
                }
            }
            return list;
        }

        private void AddExpenseAndUpdateLastDate(Expense exp, int originalId)
        {
            using (var conn = Data.Database.GetConnection())
            {
                conn.Open();
                string insert = @"
                    INSERT INTO expenses (user_id, category_id, amount, description, expense_date)
                    VALUES (@uid, @cid, @amt, @desc, @date)";
                using (var cmd = new MySqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", exp.UserId);
                    cmd.Parameters.AddWithValue("@cid", exp.CategoryId);
                    cmd.Parameters.AddWithValue("@amt", exp.Amount);
                    cmd.Parameters.AddWithValue("@desc", exp.Description ?? "");
                    cmd.Parameters.AddWithValue("@date", exp.ExpenseDate);
                    cmd.ExecuteNonQuery();
                }
                string update = "UPDATE expenses SET last_added_date = @today WHERE expense_id = @id";
                using (var cmd = new MySqlCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@today", DateTime.Today);
                    cmd.Parameters.AddWithValue("@id", originalId);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}