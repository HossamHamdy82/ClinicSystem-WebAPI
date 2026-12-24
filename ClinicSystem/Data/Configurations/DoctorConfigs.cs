using ClinicSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Data.Configurations
{
    public class DoctorConfigs : BaseEntityConfigs<Doctor>, IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            base.Configure(builder);

            builder.Property(d => d.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.Email)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.HasIndex(d => d.Email).IsUnique();

            builder.Property(d => d.Phone)
                   .IsRequired()
                   .HasMaxLength(20);
            builder.HasIndex(d => d.Phone).IsUnique();

            builder.Property(d => d.Title).HasConversion<string>().HasMaxLength(20);

            builder.HasOne(d => d.Clinic)
                   .WithMany(c => c.Doctors)
                   .HasForeignKey(d => d.ClinicId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
