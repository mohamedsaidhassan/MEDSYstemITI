using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");

            builder.HasKey(p => p.Id);

            // FirstName, LastName and Age are fully private (private getter
            // AND setter) on Patient, so a typed lambda like `p => p.FirstName`
            // will not compile from this class. Mapping by string name lets
            // EF Core still read/write them via reflection. See README - this
            // also means the rest of your application currently has no way
            // to set or read these values on a Patient instance.
            builder.Property<string>("FirstName")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property<string>("LastName")
                .IsRequired()
                .HasMaxLength(100);

            builder.Property<int>("Age");

            builder.Property(p => p.DateOfBirth)
                .IsRequired();

            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}
