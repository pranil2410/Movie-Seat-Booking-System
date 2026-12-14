using Microsoft.AspNetCore.Mvc;
using MovieSeatBookingMVC.Models;
using MovieSeatBookingMVC.Services;

namespace MovieSeatBookingMVC.Controllers;

public sealed class HomeController(BookingRepository repository, IWebHostEnvironment environment) : Controller
{
    public IActionResult Index(Genre? genre)
    {
        ViewBag.SelectedGenre = genre;
        var bookingsFile = Path.Combine(environment.ContentRootPath, "Data", "bookings.txt");
        ViewBag.RecentBookings = System.IO.File.Exists(bookingsFile)
            ? System.IO.File.ReadLines(bookingsFile).Reverse().Take(5).ToList()
            : new List<string>();
        return View(repository.GetAllShows(genre));
    }

    [HttpGet]
    public IActionResult AddMovie() => View(new AddMovieViewModel { ReleaseDate = DateTime.Today });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult AddMovie(AddMovieViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var show = repository.AddShow(new MovieShow
        {
            Title = model.Title.Trim(),
            Genre = model.Genre,
            ShowTime = model.ReleaseDate.ToString("MMM d, yyyy", System.Globalization.CultureInfo.InvariantCulture),
            ScreenName = model.ScreenName.Trim(),
            TicketPrice = model.TicketPrice,
            PosterUrl = string.IsNullOrWhiteSpace(model.PosterUrl) ? null : model.PosterUrl.Trim()
        });

        TempData["Success"] = $"{show.Title} was added to the movie list.";
        return RedirectToAction(nameof(Index));
    }
}
