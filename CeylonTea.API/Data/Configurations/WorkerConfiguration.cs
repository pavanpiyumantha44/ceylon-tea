using CeylonTea.API.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CeylonTea.API.Data.Configurations;

public class WorkerConfiguration : IEntityTypeConfiguration<Worker>
{
    public void Configure(EntityTypeBuilder<Worker> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(w => w.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(w => w.Nic)
            .IsRequired()
            .HasMaxLength(12);

        builder.HasIndex(w => w.Nic)
            .IsUnique();

        builder.Property(w => w.ContactNumber)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(w => w.Address)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(w => w.Gender)
            .HasConversion<string>();

        builder.Property(w => w.JobType)
            .HasConversion<string>();

        builder.Property(w => w.CreatedById)
            .IsRequired();

        builder.Property(w => w.UpdatedById)
            .IsRequired();

        // CreatedBy relationship
        builder.HasOne(w => w.CreatedBy)
            .WithMany()
            .HasForeignKey(w => w.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        // UpdatedBy relationship
        builder.HasOne(w => w.UpdatedBy)
            .WithMany()
            .HasForeignKey(w => w.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);

        // Soft delete filter — IsDeleted records are invisible by default
        builder.HasQueryFilter(w => !w.IsDeleted);
    }
}