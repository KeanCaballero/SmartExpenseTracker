using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Data
{
    public class BudgetRepository
    {
        public List<Budget> GetBudgetsWithSpending(int userId, int month, int year)
        {
            var list = new List<Budget>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT b.*, c.name as category_name,
                               COALESCE(SUM(e.amount), 0) as amount_spent
                               FROM budgets b
                               JOIN categories c ON b.category_id = c.category_id
                               LEFT JOIN expenses e ON e.category_id = b.category_id
                                   AND e.user_id = b.user_id
                                   AND MONTH(e.expense_date) = @month
                                   AND YEAR(e.expense_date) = @year
                               WHERE b.user_id = @uid AND b.month = @month AND b.year = @year
                               GROUP BY b.budget_id, b.category_id, c.name, b.amount_limit, b.month, b.year, b.user_id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapBudget(reader));
                }
            }
            return list;
        }

        public bool Upsert(Budget budget)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO budgets (user_id, category_id, amount_limit, month, year)
                               VALUES (@uid, @cid, @limit, @month, @year)
                               ON DUPLICATE KEY UPDATE amount_limit = @limit";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", budget.UserId);
                    cmd.Parameters.AddWithValue("@cid", budget.CategoryId);
                    cmd.Parameters.AddWithValue("@limit", budget.AmountLimit);
                    cmd.Parameters.AddWithValue("@month", budget.Month);
                    cmd.Parameters.AddWithValue("@year", budget.Year);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int budgetId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM budgets WHERE budget_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", budgetId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Budget MapBudget(MySqlDataReader r) => new Budget
        {
            BudgetId = r.GetInt32("budget_id"),
            UserId = r.GetInt32("user_id"),
            CategoryId = r.GetInt32("category_id"),
            CategoryName = r.GetString("category_name"),
            AmountLimit = r.GetDecimal("amount_limit"),
            AmountSpent = r.GetDecimal("amount_spent"),
            Month = r.GetInt32("month"),
            Year = r.GetInt32("year")
        };
    }
}
