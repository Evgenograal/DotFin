using DotFinData.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotFinData.Data.Configuration
{
    public class SavingTransactionConfiguration : IEntityTypeConfiguration<SavingTransaction>
    {
        public void Configure(EntityTypeBuilder<SavingTransaction> builder)
        {
            builder.ToTable("SavingTransactions");
            builder.HasKey(x => x.Id);

            builder.Property(st => st.Amount).IsRequired();
            builder.Property(st => st.Date).IsRequired();
            builder.Property(st => st.Note);
        }
    }
}
