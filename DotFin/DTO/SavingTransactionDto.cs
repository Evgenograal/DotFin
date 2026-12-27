namespace DotFin.DTO
{
    public class SavingTransactionDto
    {
        public int Id { get; set; }
        public int SavingsGoalId { get; set; }

        public decimal Amount { get; set; }
        public DateOnly Date { get; set; }
        public string? Note { get; set; }
    }
}
