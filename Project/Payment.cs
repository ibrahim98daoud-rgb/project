using Domain.Enums;

namespace Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }

        public Guid BookingId { get; set; }

        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }

        public PaymentStatus Status { get; set; }

        public string TransactionId { get; set; }

        public DateTime? PaidAt { get; set; }

        // Navigation Property
        public Booking Booking { get; set; }

        public ICollection<Refund> Refunds { get; set; }
    }
}