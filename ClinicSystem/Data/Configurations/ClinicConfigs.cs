using ClinicSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Data.Configurations
{
    public class ClinicConfigs : BaseEntityConfigs<Clinic> , IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            base.Configure(builder);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(c => c.Name).IsUnique();

            builder.Property(c => c.Specialty)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Location)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Phone)
                   .IsRequired()
                   .HasMaxLength(20);
        }
    }
}
