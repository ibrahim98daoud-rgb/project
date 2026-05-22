namespace Domain.Entities
{
    public class Review
    {
        public Guid Id { get; set; }

        public Guid EventId { get; set; }

        public string AttendeeId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public bool IsHidden { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public Event Event { get; set; }

        public ApplicationUser Attendee { get; set; }
    }
}