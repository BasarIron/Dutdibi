namespace dutdibi.Models
{
    public class Table
    {
        public int Id { get; set; }

        public string TableNumber { get; set; } = null!;

        public int Capacity { get; set; }

        public bool IsAvailable { get; set; } = true;
        public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}