namespace dutdibi.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public int GuessCount { get; set; }
        public string? Note { get; set; }
        public DateTime ReservationDate { get; set; }
    }
}