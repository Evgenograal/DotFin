using DotFin.DTO;
using DotFinData.Data;
using Microsoft.EntityFrameworkCore;

namespace DotFin.Services
{
    public class SavingsService
    {
        private readonly IDbContextFactory<AppDbContext> _dbFactory;
        
        public SavingsService(IDbContextFactory<AppDbContext> dbContext)
        {
            _dbFactory = dbContext;
        }

        public async Task<IReadOnlyList<SavingsGoalDto>> GetAllSavingsAsync(CancellationToken ct = default)
        {
            await using var context = await _dbFactory.CreateDbContextAsync(ct);

            var goals = await context.SavingsGoals
                .AsNoTracking()
                .Select(sg => new 
                {
                    sg.Id,
                    sg.Name,
                    sg.TargetAmount,
                    sg.Deadline,
                    Amounts = sg.Transactions.Select(t => t.Amount).ToList()
                }).ToListAsync(ct);

            return goals.Select(sg => new SavingsGoalDto
                { 
                    Id = sg.Id,
                    Name = sg.Name,
                    TargetAmount = sg.TargetAmount,
                    Deadline = sg.Deadline,
                    CurrentAmount = sg.Amounts.Sum()
                }).ToList();
        }
    }
}
