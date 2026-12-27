namespace DotFin.DTO
{
    public class SavingsGoalDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public DateOnly? Deadline { get; set; }
        public decimal CurrentAmount => Transactions.Sum(t => t.Amount);

        public ICollection<SavingTransactionDto> Transactions { get; set; } = new List<SavingTransactionDto>();
    }
}
