namespace DotFinData.Models
{
    public class SavingTransaction
    {
        public int Id { get; set; }
        public int SavingsGoalId { get; set; }
        public SavingsGoal SavingsGoal { get; set; } = null!;

        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public string? Note { get; set; }
    }
}
