using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MovieTicketWeb.Models;
using MovieTicketWeb.Data;

namespace MovieTicketWeb.Controllers;

public class HomeController : Controller
{
    // A controller stores the request-scoped database context in its private readonly field.
    private readonly MovieTicketDbContext _db;

    // Dependency injection: ASP.NET Core supplies db to this controller when it is created.
    public HomeController(MovieTicketDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Controller reads the latest catalog from SQLite instead of creating six hard-coded movies.
        List<Movie> movies = Methods.LoadMovies(_db);
        return View(movies);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
