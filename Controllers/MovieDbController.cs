using Microsoft.AspNetCore.Authorization; // Enables [Authorize].
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;     // Include()
using MovieTicketWeb.Data;
using MovieTicketWeb.Models;

namespace MovieTicketWeb.Controllers;

// Week 12: the theater manager's page for the Movie Database table.
// A new area of the site = a new controller: MovieDbController, the folder Views/MovieDb/,
// and forms that say asp-controller="MovieDb" (the same rule as OrderController in HW4).
[Authorize(Roles = "Admin")] // Only an authenticated Admin can call this controller.
public class MovieDbController : Controller
{
    // Access the database through dependency injection.
    private readonly MovieTicketDbContext _db;

    // Dependency injection: ASP.NET Core supplies _db to this controller when it is created.
    public MovieDbController(MovieTicketDbContext db)
    {
        _db = db;
    }

    // Door 1: [GET] /MovieDb/MovieDatabase shows every movie with its formats and showtimes.
    [HttpGet]
    public IActionResult MovieDatabase()
    {
        List<MovieDb> movies = _db.MovieDbs
            .Include(m => m.Options)
            .Include(m => m.TimeSlots)
            .ToList();
        return View(movies); // Opens Views/MovieDb/MovieDatabase.cshtml
    }

    // Door 2: [POST]
    // send data to Actions instead of a page for example AddMovie
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddMovie(string title, string genre, double price2D, double price3D, double priceImax, int seats)
    {
        MovieDb movie = new MovieDb();
        movie.Title = title;
        movie.Genre = genre;

        // learn to use AddOption() helper function
        AddOption(movie, "2D", price2D, seats);
        AddOption(movie, "3D", price3D, seats);
        AddOption(movie, "IMAX", priceImax, seats);

        _db.MovieDbs.Add(movie);                             // remembered ... the input values
        _db.SaveChanges();                                   // ... now written: INSERT INTO MovieDbs, INSERT INTO MovieDbOptions
        return RedirectToAction("MovieDatabase");            // POST-Redirect-GET: the browser asks for the page again
    }

    // Door 2: [POST] send actions to AddTimeSLot.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddTimeSlot(int movieId, DateOnly showDate, TimeOnly startTime)
    {
        MovieDb? movie = _db.MovieDbs.Find(movieId);     // SELECT ... WHERE MovieId = movieId (null if not found)
        if (movie == null || !ModelState.IsValid)
        {
            return RedirectToAction("MovieDatabase");    // unknown movie, or a date/time that did not bind
        }
        MovieDbTimeSlot slot = new MovieDbTimeSlot();
        slot.MovieId = movieId;                                 // the foreign key: this showtime belongs to that movie
        slot.ShowDate = showDate;
        slot.StartTime = startTime;
        _db.MovieDbTimeSlots.Add(slot);
        _db.SaveChanges();                                      // INSERT INTO MovieDbTimeSlots ...
        return RedirectToAction("MovieDatabase");
    }

    // Door 2: [POST] remove one movie. Its formats and showtimes go with it (cascade delete).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveMovie(int movieId)
    {
        MovieDb? movie = _db.MovieDbs
            .Include(m => m.Options)                              // load the children too, so EF deletes them with the movie
            .Include(m => m.TimeSlots)
            .FirstOrDefault(m => m.MovieId == movieId);           // null if there is no such movie
        if (movie != null)
        {
            _db.MovieDbs.Remove(movie);                           // DELETE FROM MovieDbOptions ..., MovieDbTimeSlots ..., MovieDbs ...
            _db.SaveChanges();
        }
        return RedirectToAction("MovieDatabase");
    }

    // Door 2: [POST] remove one showtime.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveTimeSlot(int timeSlotId)
    {
        MovieDbTimeSlot? slot = _db.MovieDbTimeSlots.Find(timeSlotId);
        if (slot != null)
        {
            _db.MovieDbTimeSlots.Remove(slot);
            _db.SaveChanges();
        }
        return RedirectToAction("MovieDatabase");
    }

    // The three formats are added the same way, so the repeated lines live in one small method.
    private static void AddOption(MovieDb movie, string format, double price, int seats)
    {
        if (price <= 0)
        {
            return;                               // 0 = the theater does not offer this format
        }
        MovieDbOption option = new MovieDbOption();
        option.Format = format;
        option.Price = price;
        option.AvailableSeats = seats;
        movie.Options.Add(option);           // EF fills in option.MovieId when it saves the movie
    }

    // Door 1: [GET] /MovieDb/OrderDatabase lists all saved orders.
    [HttpGet]
    public IActionResult OrderDatabase()
    {
        // 1. Read every order with its ticket lines, newest first.
        List<OrderDb> orders = _db.OrderDbs
            .Include(order => order.Items)
            .OrderByDescending(order => order.OrderDate)
            .ToList();

        // 2. Send the list to the page.
        return View(orders); // Opens Views/MovieDb/OrderDatabase.cshtml
    }

    // Week 16 (AI-assisted feature): [GET] /MovieDb/SalesDashboard summarizes every saved order.
    // Admin only, because the whole controller has [Authorize(Roles = "Admin")].
    [HttpGet]
    public IActionResult SalesDashboard()
    {
        // 1. Read every order with its ticket lines. ToList() runs the query;
        //    the totals below are calculated in C# so they work the same on SQLite and Azure SQL.
        List<OrderDb> orders = _db.OrderDbs
            .Include(order => order.Items)
            .ToList();

        // 2. Flatten the ticket lines of all orders into one list.
        List<OrderDbItem> items = orders.SelectMany(order => order.Items).ToList();

        // 3. Header numbers.
        SalesDashboardViewModel dashboard = new SalesDashboardViewModel();
        dashboard.TotalOrders = orders.Count;
        dashboard.TotalTickets = orders.Sum(order => order.TotalTickets);
        dashboard.TicketSales = orders.Sum(order => order.Subtotal);
        dashboard.TotalCollected = orders.Sum(order => order.FinalTotal);
        dashboard.AverageOrder = orders.Count == 0 ? 0 : orders.Average(order => order.FinalTotal);

        // 4. Ticket sales by movie (uses the title copied into each receipt line).
        dashboard.ByMovie = items
            .GroupBy(item => item.MovieTitle)
            .Select(group => new SalesLine
            {
                Label = group.Key,
                Tickets = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item => item.Subtotal)
            })
            .OrderByDescending(line => line.Revenue)
            .ToList();

        // 5. Ticket sales by format (2D, 3D, IMAX).
        dashboard.ByFormat = items
            .GroupBy(item => item.Format)
            .Select(group => new SalesLine
            {
                Label = group.Key,
                Tickets = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item => item.Subtotal)
            })
            .OrderByDescending(line => line.Tickets)
            .ToList();

        // 6. The five newest orders.
        dashboard.RecentOrders = orders
            .OrderByDescending(order => order.OrderDate)
            .Take(5)
            .ToList();

        return View(dashboard); // Opens Views/MovieDb/SalesDashboard.cshtml
    }

    // Door 1: GET /MovieDb/UserDatabase reads the same UserDbs table.
    [HttpGet]
    public IActionResult UserDatabase()
    {
        List<UserDb> users = _db.UserDbs
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .ToList(); // Execute the query.
        return View(users); // Views/MovieDb/UserDatabase.cshtml
    }

    // Door 2: POST /MovieDb/ChangeRole updates the selected role.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangeRole(int userId, string role)
    {
        UserDb? user = _db.UserDbs.Find(userId);
        if (user == null)
        {
            return NotFound(); // Return HTTP 404 if that UserId does not exist.
        }
        user.Role = role;
        _db.SaveChanges(); // Save the updated role to the UserDbs table in SQLite.
        return RedirectToAction("UserDatabase");
    }
}
