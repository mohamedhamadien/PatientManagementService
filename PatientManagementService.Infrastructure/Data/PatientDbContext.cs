using Microsoft.EntityFrameworkCore;
using PatientManagementService.Domain.Entities;
using PatientManagementService.Infrastructure.EntityConfigurations;

namespace PatientManagementService.Infrastructure.Data
{
    public class PatientDbContext : DbContext
    {
        public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<InsurancePolicy> InsurancePolicies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new PatientConfiguration());
            modelBuilder.ApplyConfiguration(new InsurancePolicyConfiguration());

            // Configure enum conversion for PatientStatus
            modelBuilder.Entity<Patient>()
                .Property(p => p.Status)
                .HasConversion<string>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
