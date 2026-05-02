namespace SmartExpenseTracker.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public int? UserId { get; set; } // NULL = global category
    }
}
