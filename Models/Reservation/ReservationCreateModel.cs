namespace dutdibi.Models
{
    public class ReservationCreateModel
    {
        public string Name { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int GuessCount { get; set; }
        public string Note { get; set; } = null!;
        public DateTime ReservationDate { get; set; }
    }
}