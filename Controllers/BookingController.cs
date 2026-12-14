using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using MovieSeatBookingMVC.Exceptions;
using MovieSeatBookingMVC.Models;
using MovieSeatBookingMVC.Services;

namespace MovieSeatBookingMVC.Controllers;

public sealed class BookingController(BookingRepository repository) : Controller
{
    private const string SelectedSeatsKey = "SelectedSeats";
    private const string MovieIdKey = "SelectedMovieId";

    [HttpGet]
    public IActionResult SelectSeats(int id)
    {
        var show = repository.GetShowById(id);
        if (show is null) return NotFound();
        var selected = GetSelectedSeats();
        if (HttpContext.Session.GetInt32(MovieIdKey) != id) { selected = []; SaveSelectedSeats(selected); HttpContext.Session.SetInt32(MovieIdKey, id); }
        return View(new SeatSelectionViewModel { Movie = show, SelectedSeats = selected, TotalAmount = selected.Count * show.TicketPrice, SeatGrid = repository.BuildSeatGrid(show, selected) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ToggleSeat(int movieId, string seatCode)
    {
        var show = repository.GetShowById(movieId);
        if (show is null) return NotFound();
        if (HttpContext.Session.GetInt32(MovieIdKey) != movieId) { SaveSelectedSeats([]); HttpContext.Session.SetInt32(MovieIdKey, movieId); }
        var valid = Enumerable.Range(0, show.Rows).SelectMany(r => Enumerable.Range(0, show.Columns).Select(c => $"{(char)('A' + r)}{c + 1}")).Contains(seatCode, StringComparer.OrdinalIgnoreCase);
        if (!valid) return BadRequest();
        if (show.BookedSeats.Contains(seatCode, StringComparer.OrdinalIgnoreCase)) TempData["Error"] = "That seat has already been booked.";
        else
        {
            var seats = GetSelectedSeats();
            var existing = seats.FirstOrDefault(s => string.Equals(s, seatCode, StringComparison.OrdinalIgnoreCase));
            if (existing is not null) seats.Remove(existing);
            else if (seats.Count >= 6) TempData["Error"] = "You can select up to 6 seats per booking.";
            else seats.Add(seatCode.ToUpperInvariant());
            SaveSelectedSeats(seats);
        }
        return RedirectToAction(nameof(SelectSeats), new { id = movieId });
    }

    [HttpGet]
    public IActionResult Checkout()
    {
        var model = BuildCheckoutModel();
        if (model is null) return RedirectToAction(nameof(SelectSeats), new { id = HttpContext.Session.GetInt32(MovieIdKey) ?? 1 });
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult ConfirmBooking(CheckoutViewModel model)
    {
        var checkout = BuildCheckoutModel();
        if (checkout is null) { TempData["Error"] = "Your seat selection expired. Please select seats again."; return RedirectToAction(nameof(SelectSeats), new { id = model.MovieId }); }
        model.MovieId = checkout.MovieId;
        model.MovieTitle = checkout.MovieTitle;
        model.ShowTime = checkout.ShowTime;
        model.SelectedSeats = checkout.SelectedSeats;
        model.TotalAmount = checkout.TotalAmount;
        if (!ModelState.IsValid) return View("Checkout", model);
        try
        {
            var ticket = repository.ConfirmBooking(model.MovieId, model.SelectedSeats, model.CustomerName, model.CustomerEmail);
            TempData["ConfirmedTicket"] = JsonSerializer.Serialize(ticket);
            HttpContext.Session.Remove(SelectedSeatsKey);
            HttpContext.Session.Remove(MovieIdKey);
            return RedirectToAction(nameof(Confirmation));
        }
        catch (SeatAlreadyBookedException ex) { TempData["Error"] = ex.Message; return RedirectToAction(nameof(SelectSeats), new { id = model.MovieId }); }
        catch (BookingSessionExpiredException ex) { TempData["Error"] = ex.Message; return RedirectToAction(nameof(SelectSeats), new { id = model.MovieId }); }
    }

    [HttpGet]
    public IActionResult Confirmation()
    {
        if (TempData["ConfirmedTicket"] is not string json) return RedirectToAction("Index", "Home");
        var ticket = JsonSerializer.Deserialize<TicketConfirmationViewModel>(json);
        return ticket is null ? RedirectToAction("Index", "Home") : View(ticket);
    }

    private CheckoutViewModel? BuildCheckoutModel()
    {
        var id = HttpContext.Session.GetInt32(MovieIdKey);
        var seats = GetSelectedSeats();
        var show = id.HasValue ? repository.GetShowById(id.Value) : null;
        if (show is null || seats.Count == 0) return null;
        return new CheckoutViewModel { MovieId = show.Id, MovieTitle = show.Title, ShowTime = show.ShowTime, SelectedSeats = seats, TotalAmount = seats.Count * show.TicketPrice };
    }

    private List<string> GetSelectedSeats() => HttpContext.Session.GetString(SelectedSeatsKey) is { } json ? JsonSerializer.Deserialize<List<string>>(json) ?? [] : [];
    private void SaveSelectedSeats(List<string> seats) => HttpContext.Session.SetString(SelectedSeatsKey, JsonSerializer.Serialize(seats));
}
