namespace CorporateEventManagement.Entities
{
    public class Expense
    {
        public int ExpenseId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; } = string.Empty;

        // Foreign Key: Her harcama bir göreve bağlıdır
        public int TaskId { get; set; }
    }
}