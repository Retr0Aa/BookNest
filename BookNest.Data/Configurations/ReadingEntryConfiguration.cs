using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookNest.Data.Configurations;

public sealed class ReadingEntryConfiguration : IEntityTypeConfiguration<ReadingEntry>
{
    public void Configure(EntityTypeBuilder<ReadingEntry> builder)
    {
        builder.ToTable("ReadingEntries", table =>
            table.HasCheckConstraint(
                "CK_ReadingEntries_Status",
                "[Status] IN (N'To Read', N'Reading', N'Read')"));
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Status).HasMaxLength(24).IsRequired();
        builder.Property(entry => entry.Notes).HasMaxLength(500).IsRequired();
        builder.HasOne(entry => entry.User)
            .WithMany(user => user.ReadingEntries)
            .HasForeignKey(entry => entry.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(entry => entry.Book)
            .WithMany(book => book.ReadingEntries)
            .HasForeignKey(entry => entry.BookId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
