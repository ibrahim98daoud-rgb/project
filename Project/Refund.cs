using Domain.Enums;

namespace Domain.Entities
{
    public class Refund
    {
        public Guid Id { get; set; }

        public Guid PaymentId { get; set; }

        public decimal Amount { get; set; }

        public RefundStatus Status { get; set; }

        public string Reason { get; set; }

        public DateTime? RefundedAt { get; set; }

        // Navigation Property
        public Payment Payment { get; set; }
    }
}