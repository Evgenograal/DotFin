using DotFinData.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DotFinData.Data.Configuration
{
    public class SavingsGoalConfiguration : IEntityTypeConfiguration<SavingsGoal>
    {
        public void Configure(EntityTypeBuilder<SavingsGoal> builder)
        {
            builder.ToTable("SavingsGoals");
            builder.HasKey(sg => sg.Id);

            builder.Property(sg => sg.Name).IsRequired();
            builder.Property(sg => sg.TargetAmount).IsRequired();
            builder.Property(sg => sg.Deadline);
            builder.Ignore(sg => sg.CurrentAmount);

            builder.HasMany(sg => sg.Transactions)
                .WithOne(t => t.SavingsGoal)
                .HasForeignKey(t => t.SavingsGoalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
