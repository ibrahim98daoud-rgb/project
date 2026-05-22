using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Comment)
                .HasMaxLength(1000);

            builder.HasIndex(x => new { x.EventId, x.AttendeeId })
                .IsUnique();

            builder.HasOne(x => x.Event)
                .WithMany()
                .HasForeignKey(x => x.EventId);

            builder.HasOne(x => x.Attendee)
                .WithMany()
                .HasForeignKey(x => x.AttendeeId);
        }
    }
}