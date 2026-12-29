namespace DotFinData.Models
{
    public class SavingsGoal
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal TargetAmount {  get; set; }
        public DateOnly? Deadline { get; set; }
        public decimal CurrentAmount => Transactions.Sum(t => t.Amount);

        public ICollection<SavingTransaction> Transactions { get; set; } = new List<SavingTransaction>();
    }
}
