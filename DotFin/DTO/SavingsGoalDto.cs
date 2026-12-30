namespace DotFin.DTO
{
    public class SavingsGoalDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal TargetAmount { get; set; }
        public DateOnly? Deadline { get; set; }
        public decimal CurrentAmount { get; set; }

        public ICollection<SavingTransactionDto> Transactions { get; set; } = new List<SavingTransactionDto>();
    }
}
