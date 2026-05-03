using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SmartExpenseTracker.Models;

namespace SmartExpenseTracker.Data
{
    public class UserRepository
    {
        public User GetByCredentials(string username, string password)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT * FROM users 
                               WHERE username = @user 
                               AND password_hash = SHA2(@pass, 256) 
                               AND is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    using (var reader = cmd.ExecuteReader())
                        if (reader.Read()) return MapUser(reader);
                }
            }
            return null;
        }

        public bool UsernameExists(string username)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM users WHERE username = @user";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    return (long)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public bool Register(string username, string password, string fullName)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO users (username, password_hash, full_name, role)
                               VALUES (@user, SHA2(@pass, 256), @name, 'Client')";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    cmd.Parameters.AddWithValue("@name", fullName);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<User> GetAllUsers()
        {
            var list = new List<User>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM users ORDER BY created_date DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        list.Add(MapUser(reader));
            }
            return list;
        }

        public bool SetActiveStatus(int userId, bool isActive)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE users SET is_active = @status WHERE user_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", isActive ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ── NEW: Update full name ─────────────────────────────────────────────
        public bool UpdateFullName(int userId, string fullName)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE users SET full_name = @name WHERE user_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@id", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // ── NEW: Verify current password ──────────────────────────────────────
        public bool VerifyPassword(int userId, string password)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT COUNT(*) FROM users 
                               WHERE user_id = @id 
                               AND password_hash = SHA2(@pass, 256)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.Parameters.AddWithValue("@pass", password);
                    return (long)cmd.ExecuteScalar() > 0;
                }
            }
        }

        // ── NEW: Update password ──────────────────────────────────────────────
        public bool UpdatePassword(int userId, string newPassword)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE users 
                               SET password_hash = SHA2(@pass, 256) 
                               WHERE user_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@pass", newPassword);
                    cmd.Parameters.AddWithValue("@id", userId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private User MapUser(MySqlDataReader r) => new User
        {
            UserId = r.GetInt32("user_id"),
            Username = r.GetString("username"),
            FullName = r.GetString("full_name"),
            Role = r.GetString("role"),
            IsActive = r.GetInt32("is_active") == 1,
            CreatedDate = r.GetDateTime("created_date")
        };
    }
}