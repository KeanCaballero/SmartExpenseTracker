using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace SmartExpenseTracker.Data
{
    // ── SavingsGoal model ─────────────────────────────────────────────────────
    public class SavingsGoal
    {
        public int GoalId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public decimal Target { get; set; }
        public decimal Saved { get; set; }
        public DateTime? Deadline { get; set; }

        // Percent as decimal (0.0 to 1.0) — avoids decimal*float errors
        public decimal Percent => Target > 0 ? Saved / Target : 0m;
    }

    // ── Repository ────────────────────────────────────────────────────────────
    public class SavingsGoalRepository
    {
        public List<SavingsGoal> GetForUser(int userId)
        {
            var list = new List<SavingsGoal>();
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT * FROM savings_goals
                               WHERE user_id = @uid
                               ORDER BY created_at DESC";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", userId);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) list.Add(Map(r));
                }
            }
            return list;
        }

        public bool Add(SavingsGoal g)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO savings_goals
                               (user_id, name, target, saved, deadline)
                               VALUES (@uid, @name, @target, @saved, @deadline)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@uid", g.UserId);
                    cmd.Parameters.AddWithValue("@name", g.Name);
                    cmd.Parameters.AddWithValue("@target", g.Target);
                    cmd.Parameters.AddWithValue("@saved", g.Saved);
                    cmd.Parameters.AddWithValue("@deadline", g.Deadline.HasValue
                        ? (object)g.Deadline.Value : DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateSaved(int goalId, decimal newSaved)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE savings_goals SET saved = @saved WHERE goal_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@saved", newSaved);
                    cmd.Parameters.AddWithValue("@id", goalId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Delete(int goalId)
        {
            using (var conn = Database.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM savings_goals WHERE goal_id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", goalId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private SavingsGoal Map(MySqlDataReader r) => new SavingsGoal
        {
            GoalId = r.GetInt32("goal_id"),
            UserId = r.GetInt32("user_id"),
            Name = r.GetString("name"),
            Target = r.GetDecimal("target"),
            Saved = r.GetDecimal("saved"),
            Deadline = r.IsDBNull(r.GetOrdinal("deadline"))
                       ? (DateTime?)null : r.GetDateTime("deadline")
        };
    }
}