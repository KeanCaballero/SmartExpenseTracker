using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Data
{
    public class CategoryRepository
    {
        // Get global + user-specific categories
        public List<Category> GetForUser(int userId)
        {
            var list = new List<Category>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM categories WHERE user_id IS NULL OR user_id = @uid ORDER BY name";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var reader = cmd.ExecuteReader())
                        while (reader.Read())
                            list.Add(MapCategory(reader));
                }
            }
            return list;
        }

        public List<Category> GetAll()
        {
            var list = new List<Category>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM categories ORDER BY name";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        list.Add(MapCategory(reader));
            }
            return list;
        }

        public bool Add(string name, int? userId = null)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO categories (name, user_id) VALUES (@name, @uid)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@uid", (object)userId ?? System.DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Update(int categoryId, string newName)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE categories SET name = @name WHERE category_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", newName);
                    cmd.Parameters.AddWithValue("@id", categoryId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int categoryId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM categories WHERE category_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", categoryId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private Category MapCategory(MySqlDataReader r) => new Category
        {
            CategoryId = r.GetInt32("category_id"),
            Name = r.GetString("name"),
            UserId = r.IsDBNull(r.GetOrdinal("user_id")) ? (int?)null : r.GetInt32("user_id")
        };
    }
}
