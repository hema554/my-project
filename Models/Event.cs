namespace Booking_System.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public DateTime Date { get; set; }
        public string? Description { get; set; }
        public string? OrganizerName { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}
