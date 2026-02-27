using NewTemplate.Models.RiskScore;
using Microsoft.EntityFrameworkCore;
using NewTemplate.Models;

namespace NewTemplate.Data
{
    public class FraudShieldDbContext : DbContext
    {
        public FraudShieldDbContext(DbContextOptions<FraudShieldDbContext> options) : base(options) { }

        public DbSet<Transaction> Transaction { get; set; }//webcontext

        public DbSet<RiskScore> RiskScore { get; set; }
        public DbSet<Scenario> Scenarios { get; set; }
        public DbSet<DetectionRule> DetectionRule { get; set; }
        public object Transactions { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fix for decimal precision warning
            modelBuilder.Entity<Transaction>()//--
                .Property(t => t.Amount)
                .HasPrecision(18, 2); // 18 digits, 2 decimal places

            // RiskScore precision
            modelBuilder.Entity<RiskScore>()
                .Property(rs => rs.ScoreValue)
                .HasPrecision(5, 2);

            // Relationship: Transaction → RiskScore
            modelBuilder.Entity<RiskScore>()
            .HasOne(rs => rs.Transaction)
            .WithMany() // one transaction can have many risk scores
           .HasForeignKey(rs => rs.TransactionID)
           .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);//--

            modelBuilder.Entity<DetectionRule>()
    .Property(dr => dr.Threshold)
    .HasPrecision(18, 2); // 18 digits, 2 decimal places

        }
    }
}
