using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;     // Include()
using MovieTicketWeb.Models;
using MovieTicketWeb.Data;

namespace MovieTicketWeb.Controllers;


public class OrderController : Controller
{
    // Week 12: Give OrderController access to the database.
    private readonly MovieTicketDbContext _db;

    // Dependency injection: ASP.NET Core supplies _db to this controller when it is created.
    public OrderController(MovieTicketDbContext db)
    {
        _db = db;
    }

    // Door 2 for Index.cshtml: [POST] the movie choices from Index.cshtml -> ReviewOrder.cshtml.
    // HW4: every [HttpPost] door also gets [ValidateAntiForgeryToken].
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ReviewOrder(List<int> movieId, List<string> format, List<int> quantity, List<int> timeSlotId)
    {
        List<Movie> movies = Methods.LoadMovies(_db);

        List<TicketOrder> orders = Methods.BuildOrders(movieId, format, quantity, timeSlotId, movies);
        return View(orders); // Opens Views/Order/ReviewOrder.cshtml
    }

    // Door 1 for PlaceOrder.cshtml: [GET] show the empty payment form.
    // The order arrives in the URL from the "Continue to Payment" form on ReviewOrder.cshtml.
    [HttpGet]
    public IActionResult PlaceOrder(List<int> movieId, List<string> format, List<int> quantity, List<int> timeSlotId)
    {
        // 1. Create a new, empty PaymentViewModel and save it in a variable named payment.
        PaymentViewModel payment = new PaymentViewModel();

        // 2. Copy the four lists into payment.
        payment.MovieId = movieId;
        payment.Format = format;
        payment.Quantity = quantity;
        // Preserve the selection so the payment form can submit the fourth list again.
        payment.TimeSlotId = timeSlotId;

        // 3. Retrieve movie information from the database.
        List<Movie> movies = Methods.LoadMovies(_db);

        // 4. Rebuild the complete order for the payment summary.
        // GET rebuilds the order for the payment summary: each HTTP request is independent.
        payment.Orders = Methods.BuildOrders(movieId, format, quantity, timeSlotId, movies);

        // 5. Send it to the page.
        return View(payment); // Opens Views/Order/PlaceOrder.cshtml
    }

    // Door 2 for PlaceOrder.cshtml: [POST] check the payment, then confirm it or send it back.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult PlaceOrder(PaymentViewModel payment)
    {
        // Model binding has already filled payment and checked every attribute in PaymentViewModel.cs.
        // The rules below cannot be written as attributes, so the controller checks them.

        // Week 12: Read the movies from the SQLite database.
        List<Movie> movies = Methods.LoadMovies(_db);

        // POST rebuilds from validated database movies; never trust prices supplied by the browser.
        List<TicketOrder> orders = Methods.BuildOrders(payment.MovieId, payment.Format, payment.Quantity, payment.TimeSlotId, movies);

        // Give the payment view the reconstructed orders.
        payment.Orders = orders;

        // Rule 1: the order must contain at least one ticket.
        if (orders.Count == 0)
        {
            ModelState.AddModelError("", "Your order has no tickets. Go back to Movies and choose at least one ticket.");
        }

        // Rule 2: the card cannot be expired.
        if (payment.ExpYear == DateTime.Today.Year
            && payment.ExpMonth >= 1
            && payment.ExpMonth < DateTime.Today.Month)
        {
            ModelState.AddModelError("ExpMonth", "This card has expired.");
        }

        // Decide: if anything is wrong, send the same form back with the error messages.
        if (!ModelState.IsValid)
        {
            return View(payment); // Same PlaceOrder.cshtml: typed values stay, messages show.
        }

        // HW5 Step 1: every check passed, so turn the order into database rows
        // (objects -> rows, the mirror image of Methods.LoadMovies).
        var receipt = Methods.Checkout(orders);
        OrderDb order = new OrderDb();

        // 1. Fill the nine header properties: OrderDate = DateTime.Now;
        // FullName and Email from payment; CardLastFour = payment.CardNumber.Substring(12);
        // the five totals from receipt (receipt.TotalTickets, receipt.Subtotal,
        // receipt.ServiceFee, receipt.KansasTax, receipt.FinalTotal).
        order.OrderDate = DateTime.Now;
        order.FullName = payment.FullName;
        order.Email = payment.Email;
        order.CardLastFour = payment.CardNumber.Substring(12);
        order.TotalTickets = receipt.TotalTickets;
        order.Subtotal = receipt.Subtotal;
        order.ServiceFee = receipt.ServiceFee;
        order.KansasTax = receipt.KansasTax;
        order.FinalTotal = receipt.FinalTotal;

        // 2. foreach (TicketOrder line in orders): create one OrderDbItem, copy MovieTitle,
        // TimeSlotId, Showtime, Format, UnitPrice, Quantity, and Subtotal from line
        // (see the Step C1 table), then order.Items.Add(item);
        foreach (TicketOrder line in orders)
        {
            OrderDbItem item = new OrderDbItem();
            item.MovieTitle = line.Movie.Title;
            item.TimeSlotId = line.TimeSlotId;
            item.Showtime = line.Showtime;
            item.Format = line.Option.Format;
            item.UnitPrice = line.Option.Price;
            item.Quantity = line.Quantity;
            item.Subtotal = line.Subtotal;
            order.Items.Add(item);
        }

        // HW5 Step 2: save. One SaveChanges writes the order row and every item row.
        _db.OrderDbs.Add(order);
        _db.SaveChanges(); // after this line, order.OrderId holds the new receipt number

        // HW5 Step 3: POST-Redirect-GET. Send the browser to the receipt's own address.
        return RedirectToAction("PaymentConfirmation", new { id = order.OrderId });
    }

    // HW5: [GET] /Order/PaymentConfirmation/7 reads order 7 from the database and shows it.
    // The page shows what was SAVED, not what was posted.
    [HttpGet]
    public IActionResult PaymentConfirmation(int id)
    {
        // 1. Read the row and its ticket lines:
        OrderDb? order = _db.OrderDbs
            .Include(row => row.Items)
            .FirstOrDefault(row => row.OrderId == id);

        // 2. If order is null, return NotFound(); (HTTP 404: there is no receipt with that number)
        if (order == null)
        {
            return NotFound();
        }

        // 3. Otherwise return View(order); (opens Views/Order/PaymentConfirmation.cshtml with an OrderDb as Model)
        return View(order);
    }
}
