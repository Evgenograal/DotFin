using DotFinData.Data;
using Microsoft.EntityFrameworkCore;

namespace DotFin.Services
{
    public class SavingsService
    {
        private readonly IDbContextFactory<AppDbContext> _dbContext;
        
        public SavingsService(IDbContextFactory<AppDbContext> dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
