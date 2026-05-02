using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Data
{
    public class ExpenseRepository
    {
        public List<Expense> GetByUserAndMonth(int userId, int month, int year)
        {
            var list = new List<Expense>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT e.*, c.name as category_name 
                               FROM expenses e 
                               JOIN categories c ON e.category_id = c.category_id 
                               WHERE e.user_id = @userId 
                                 AND MONTH(e.expense_date) = @month 
                                 AND YEAR(e.expense_date) = @year 
                               ORDER BY e.expense_date DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@userId", userId);
                    cmd.Parameters.AddWithValue("@month", month);
                    cmd.Parameters.AddWithValue("@year", year);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapExpense(reader));
                }
            }
            return list;
        }

        public List<Expense> GetByUserAndDateRange(int userId, DateTime from, DateTime to)
        {
            var list = new List<Expense>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT e.*, c.name as category_name 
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
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapExpense(reader));
                }
            }
            return list;
        }

        public List<Expense> GetAllExpenses()
        {
            var list = new List<Expense>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT e.*, c.name as category_name 
                               FROM expenses e 
                               JOIN categories c ON e.category_id = c.category_id 
                               ORDER BY e.expense_date DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        list.Add(MapExpense(reader));
            }
            return list;
        }

        public bool Add(Expense expense)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO expenses (user_id, category_id, amount, description, expense_date)
                               VALUES (@uid, @cid, @amt, @desc, @date)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", expense.UserId);
                    cmd.Parameters.AddWithValue("@cid", expense.CategoryId);
                    cmd.Parameters.AddWithValue("@amt", expense.Amount);
                    cmd.Parameters.AddWithValue("@desc", expense.Description ?? "");
                    cmd.Parameters.AddWithValue("@date", expense.ExpenseDate.Date);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Update(Expense expense)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE expenses SET category_id=@cid, amount=@amt, 
                               description=@desc, expense_date=@date 
                               WHERE expense_id=@id AND user_id=@uid";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cid", expense.CategoryId);
                    cmd.Parameters.AddWithValue("@amt", expense.Amount);
                    cmd.Parameters.AddWithValue("@desc", expense.Description ?? "");
                    cmd.Parameters.AddWithValue("@date", expense.ExpenseDate.Date);
                    cmd.Parameters.AddWithValue("@id", expense.ExpenseId);
                    cmd.Parameters.AddWithValue("@uid", expense.UserId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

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

        private Expense MapExpense(MySqlDataReader r) => new Expense
        {
            ExpenseId = r.GetInt32("expense_id"),
            UserId = r.GetInt32("user_id"),
            CategoryId = r.GetInt32("category_id"),
            CategoryName = r.GetString("category_name"),
            Amount = r.GetDecimal("amount"),
            Description = r.IsDBNull(r.GetOrdinal("description")) ? "" : r.GetString("description"),
            ExpenseDate = r.GetDateTime("expense_date"),
            CreatedAt = r.GetDateTime("created_at")
        };
    }
}
