using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientManagementService.Domain.Entities;

namespace PatientManagementService.Infrastructure.EntityConfigurations
{
    public class InsurancePolicyConfiguration : IEntityTypeConfiguration<InsurancePolicy>
    {
        public void Configure(EntityTypeBuilder<InsurancePolicy> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.ProviderName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(i => i.PolicyNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(i => i.GroupNumber)
                .HasMaxLength(50);

            builder.Property(i => i.CoverageDetails)
                .HasMaxLength(500);

            builder.Property(i => i.EffectiveDate)
                .IsRequired();

            builder.Property(i => i.ExpirationDate)
                .IsRequired();

            builder.Property(i => i.CreatedDate)
                .IsRequired();

            builder.Property(i => i.UpdatedDate)
                .IsRequired();

            // Configure many-to-one relationship with Patient (already configured in PatientConfiguration, but good for explicit clarity)
            builder.HasOne(i => i.Patient)
                   .WithMany(p => p.InsurancePolicies)
                   .HasForeignKey(i => i.PatientId)
                   .OnDelete(DeleteBehavior.Restrict); // Or .NoAction, depending on desired behavior
        }
    }
}
