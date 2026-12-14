using System.Text.Json;
using System.Globalization;
using MovieSeatBookingMVC.Exceptions;
using MovieSeatBookingMVC.Extensions;
using MovieSeatBookingMVC.Models;

namespace MovieSeatBookingMVC.Services;

public delegate void TicketBookedEventHandler(TicketConfirmationViewModel ticket);

public sealed class BookingRepository
{
    private readonly object _sync = new();
    private readonly string _showsPath;
    private readonly string _bookingsPath;
    private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();
    public event TicketBookedEventHandler? OnTicketBooked;

    public BookingRepository(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDirectory);
        _showsPath = Path.Combine(dataDirectory, "shows.json");
        _bookingsPath = Path.Combine(dataDirectory, "bookings.txt");
        OnTicketBooked += AppendBookingLog;
    }

    public List<MovieShow> GetAllShows(Genre? genreFilter = null)
    {
        lock (_sync) return LoadShows().Where(s => genreFilter is null || s.Genre == genreFilter)
            .OrderBy(s => DateTime.TryParse(s.ShowTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt) ? dt : DateTime.MaxValue)
            .ThenBy(s => s.Id)
            .ToList();
    }

    public MovieShow? GetShowById(int id)
    {
        lock (_sync) return LoadShows().FirstOrDefault(s => s.Id == id);
    }

    public MovieShow AddShow(MovieShow show)
    {
        lock (_sync)
        {
            var shows = LoadShows();
            show.Id = shows.Count == 0 ? 1 : shows.Max(existing => existing.Id) + 1;
            show.Rows = 5;
            show.Columns = 8;
            show.BookedSeats = [];
            shows.Add(show);
            SaveShows(shows);
            return show;
        }
    }

    public SeatStatus[,] BuildSeatGrid(MovieShow show, List<string> sessionSelectedSeats)
    {
        var grid = new SeatStatus[show.Rows, show.Columns];
        for (var row = 0; row < show.Rows; row++)
        for (var col = 0; col < show.Columns; col++)
        {
            var code = row.ToSeatCode(col);
            grid[row, col] = show.BookedSeats.Contains(code, StringComparer.OrdinalIgnoreCase) ? SeatStatus.Booked
                : sessionSelectedSeats.Contains(code, StringComparer.OrdinalIgnoreCase) ? SeatStatus.Selected
                : SeatStatus.Available;
        }
        return grid;
    }

    public TicketConfirmationViewModel ConfirmBooking(int movieId, IReadOnlyCollection<string> seatCodes, string customerName, string customerEmail)
    {
        TicketConfirmationViewModel ticket;
        lock (_sync)
        {
            var shows = LoadShows();
            var show = shows.FirstOrDefault(s => s.Id == movieId) ?? throw new BookingSessionExpiredException("This movie show is no longer available.");
            var seats = seatCodes.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (seats.Count == 0) throw new BookingSessionExpiredException("Your seat selection expired. Please choose seats again.");
            var validSeats = Enumerable.Range(0, show.Rows).SelectMany(r => Enumerable.Range(0, show.Columns).Select(c => r.ToSeatCode(c))).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (seats.Any(seat => !validSeats.Contains(seat))) throw new BookingSessionExpiredException("Your seat selection is invalid. Please choose seats again.");
            var taken = seats.Where(seat => show.BookedSeats.Contains(seat, StringComparer.OrdinalIgnoreCase)).ToList();
            if (taken.Count > 0) throw new SeatAlreadyBookedException($"These seats were just booked: {string.Join(", ", taken)}. Please select different seats.");
            show.BookedSeats.AddRange(seats);
            SaveShows(shows);
            ticket = new TicketConfirmationViewModel
            {
                BookingId = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(), CustomerName = customerName,
                CustomerEmail = customerEmail, MovieTitle = show.Title, ShowTime = show.ShowTime,
                ScreenName = show.ScreenName, BookedSeats = seats, TotalPaid = show.TicketPrice * seats.Count,
                BookingTimestamp = DateTime.Now
            };
            OnTicketBooked?.Invoke(ticket);
        }
        return ticket;
    }

    private List<MovieShow> LoadShows()
    {
        if (!File.Exists(_showsPath)) return [];
        return JsonSerializer.Deserialize<List<MovieShow>>(File.ReadAllText(_showsPath), JsonOptions) ?? [];
    }

    private void SaveShows(List<MovieShow> shows) => File.WriteAllText(_showsPath, JsonSerializer.Serialize(shows, JsonOptions));

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
        options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        return options;
    }

    private void AppendBookingLog(TicketConfirmationViewModel ticket)
    {
        var line = $"{ticket.BookingTimestamp:yyyy-MM-dd HH:mm:ss} | {ticket.BookingId} | {ticket.CustomerName} | {ticket.MovieTitle} ({ticket.ShowTime}) | Seats: {string.Join(", ", ticket.BookedSeats)} | {ticket.TotalPaid.ToInrFormat()}{Environment.NewLine}";
        File.AppendAllText(_bookingsPath, line);
    }
}
