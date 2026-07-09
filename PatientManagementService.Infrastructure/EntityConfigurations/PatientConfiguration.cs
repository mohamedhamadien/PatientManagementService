using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientManagementService.Domain.Entities;
using PatientManagementService.Domain.Enums;

namespace PatientManagementService.Infrastructure.EntityConfigurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.DateOfBirth)
                .IsRequired();

            builder.Property(p => p.Gender)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(p => p.AddressLine1)
                .HasMaxLength(200);

            builder.Property(p => p.City)
                .HasMaxLength(100);

            builder.Property(p => p.State)
                .HasMaxLength(100);

            builder.Property(p => p.PostalCode)
                .HasMaxLength(20);

            builder.Property(p => p.PhoneNumber)
                .HasMaxLength(20);

            builder.Property(p => p.Email)
                .HasMaxLength(100);

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion<string>(); // Already configured in DbContext, but good for explicit clarity

            builder.Property(p => p.CreatedDate)
                .IsRequired();

            builder.Property(p => p.UpdatedDate)
                .IsRequired();

            // Configure one-to-many relationship with InsurancePolicy
            builder.HasMany(p => p.InsurancePolicies)
                   .WithOne(i => i.Patient)
                   .HasForeignKey(i => i.PatientId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
