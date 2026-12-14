using System.ComponentModel.DataAnnotations;

namespace MovieSeatBookingMVC.Models;

public sealed class SeatSelectionViewModel
{
    public MovieShow Movie { get; set; } = new();
    public SeatStatus[,] SeatGrid { get; set; } = new SeatStatus[0, 0];
    public List<string> SelectedSeats { get; set; } = [];
    public decimal TotalAmount { get; set; }
}

public sealed class CheckoutViewModel
{
    public int MovieId { get; set; }
    [Required, StringLength(40, MinimumLength = 2)] public string CustomerName { get; set; } = string.Empty;
    [Required, EmailAddress] public string CustomerEmail { get; set; } = string.Empty;
    [Required, Phone] public string CustomerPhone { get; set; } = string.Empty;
    public string MovieTitle { get; set; } = string.Empty;
    public string ShowTime { get; set; } = string.Empty;
    public List<string> SelectedSeats { get; set; } = [];
    public decimal TotalAmount { get; set; }
}

public sealed class TicketConfirmationViewModel
{
    public string BookingId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string MovieTitle { get; set; } = string.Empty;
    public string ShowTime { get; set; } = string.Empty;
    public string ScreenName { get; set; } = string.Empty;
    public List<string> BookedSeats { get; set; } = [];
    public decimal TotalPaid { get; set; }
    public DateTime BookingTimestamp { get; set; }
}

public sealed class AddMovieViewModel
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public Genre Genre { get; set; }

    [Required, DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; } = DateTime.Today;

    [Required, StringLength(40)]
    public string ScreenName { get; set; } = "Screen 1";

    [Range(typeof(decimal), "1", "100000")]
    public decimal TicketPrice { get; set; } = 250m;

    [Url]
    public string? PosterUrl { get; set; }
}
