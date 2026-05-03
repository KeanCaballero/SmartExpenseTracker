using System;

namespace SmartExpenseTracker.Models
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime ExpenseDate { get; set; }
        public DateTime CreatedAt { get; set; }

        // ── Recurring Expenses (new columns in DB) ────────────────────────────
        public bool IsRecurring { get; set; } = false;
        public string RecurrenceType { get; set; }  // "daily", "weekly", "monthly", or null
    }
}