namespace WebApplication1.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public required string ImageUrl { get; set; }
        public string? Genre { get; set; }
        public int DurationMinutes { get; set; }
        public decimal TicketPrice { get; set; }
    }
}
