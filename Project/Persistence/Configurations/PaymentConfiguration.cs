using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.Method)
                .HasConversion<string>();

            builder.Property(x => x.Status)
                .HasConversion<string>();

            builder.Property(x => x.TransactionId)
                .HasMaxLength(200);

            builder.HasOne(x => x.Booking)
                .WithOne()
                .HasForeignKey<Payment>(x => x.BookingId);
        }
    }
}