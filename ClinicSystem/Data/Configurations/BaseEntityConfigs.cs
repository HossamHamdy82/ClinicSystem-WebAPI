using ClinicSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicSystem.Data.Configurations
{
    public class BaseEntityConfigs<T> : IEntityTypeConfiguration<T> where T :BaseEntity
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.CreatedAt)
                   .HasDefaultValueSql("GetDate()");
        }
    }
}
