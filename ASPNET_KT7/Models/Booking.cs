namespace BookingApi.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string ResourceType { get; set; } = string.Empty;

        public string ResourceName { get; set; } = string.Empty;

        public DateOnly BookingDate { get; set; }

        public TimeOnly BookingTime { get; set; }
    }
}