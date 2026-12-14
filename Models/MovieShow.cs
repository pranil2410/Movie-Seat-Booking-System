namespace MovieSeatBookingMVC.Models;

public sealed class MovieShow
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public Genre Genre { get; set; }
    public string ShowTime { get; set; } = string.Empty;
    public string ScreenName { get; set; } = string.Empty;
    public string? PosterUrl { get; set; }
    public decimal TicketPrice { get; set; }
    public int Rows { get; set; } = 5;
    public int Columns { get; set; } = 8;
    public List<string> BookedSeats { get; set; } = [];
}
