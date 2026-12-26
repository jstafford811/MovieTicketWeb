using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MovieTicketWeb.Data;
using MovieTicketWeb.Models;
 
static class Methods
{
    private const string theaterName = "AMC Theaters";
 
    //Displays a welcome message to the user
    public static void WelcomeMessage()
    {
        Console.WriteLine($"Welcome to {theaterName}!");
        Console.WriteLine();
    }
 
    //Builds the movie collection. Each movie holds its own list of viewing options
    public static List<Movie> CreateMovies()
    {
        List<Movie> movies = new List<Movie>();
 
        Movie akira = new Movie();
        akira.MovieId = 1;
        akira.Title = "Akira";
        akira.Genre = "Sci-Fi";
        akira.Options.Add(new MovieOption { Format = "2D", Price = 10.99, AvailableSeats = 40 });
        akira.Options.Add(new MovieOption { Format = "3D", Price = 13.99, AvailableSeats = 25 });
        akira.Options.Add(new MovieOption { Format = "IMAX", Price = 16.99, AvailableSeats = 18 });
        movies.Add(akira);
 
        Movie ghostInTheShell = new Movie();
        ghostInTheShell.MovieId = 2;
        ghostInTheShell.Title = "Ghost in the Shell";
        ghostInTheShell.Genre = "Sci-Fi";
        ghostInTheShell.Options.Add(new MovieOption { Format = "2D", Price = 12.99, AvailableSeats = 35 });
        ghostInTheShell.Options.Add(new MovieOption { Format = "3D", Price = 15.99, AvailableSeats = 25 });
        ghostInTheShell.Options.Add(new MovieOption { Format = "IMAX", Price = 18.99, AvailableSeats = 15 });
        movies.Add(ghostInTheShell);
 
        Movie princessMononoke = new Movie();
        princessMononoke.MovieId = 3;
        princessMononoke.Title = "Princess Mononoke";
        princessMononoke.Genre = "Fantasy";
        princessMononoke.Options.Add(new MovieOption { Format = "2D", Price = 11.99, AvailableSeats = 40 });
        princessMononoke.Options.Add(new MovieOption { Format = "3D", Price = 14.99, AvailableSeats = 20 });
        movies.Add(princessMononoke);
 
        Movie spiritedAway = new Movie();
        spiritedAway.MovieId = 4;
        spiritedAway.Title = "Spirited Away";
        spiritedAway.Genre = "Fantasy";
        spiritedAway.Options.Add(new MovieOption { Format = "2D", Price = 11.50, AvailableSeats = 30 });
        spiritedAway.Options.Add(new MovieOption { Format = "IMAX", Price = 15.50, AvailableSeats = 15 });
        movies.Add(spiritedAway);
 
        Movie yourName = new Movie();
        yourName.MovieId = 5;
        yourName.Title = "Your Name";
        yourName.Genre = "Romance";
        yourName.Options.Add(new MovieOption { Format = "2D", Price = 10.50, AvailableSeats = 30 });
        yourName.Options.Add(new MovieOption { Format = "3D", Price = 13.50, AvailableSeats = 20 });
        movies.Add(yourName);
 
        Movie cowboyBebop = new Movie();
        cowboyBebop.MovieId = 6;
        cowboyBebop.Title = "Cowboy Bebop: The Movie";
        cowboyBebop.Genre = "Action";
        cowboyBebop.Options.Add(new MovieOption { Format = "2D", Price = 9.99, AvailableSeats = 40 });
        cowboyBebop.Options.Add(new MovieOption { Format = "IMAX", Price = 14.99, AvailableSeats = 20 });
        movies.Add(cowboyBebop);
 
        return movies;
    }
 
    //Finds the movie with the given ID, or returns null when no movie has that ID
    public static Movie? FindMovieById(List<Movie> movies, int movieId)
    {
        return movies.FirstOrDefault(movie => movie.MovieId == movieId);
    }
 
    //Displays the main menu
    public static void DisplayMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========== AMC THEATERS ==========");
        Console.WriteLine("1. Display All Movies");
        Console.WriteLine("2. Search Movies by Format");
        Console.WriteLine("3. Purchase Tickets");
        Console.WriteLine("4. View Current Orders");
        Console.WriteLine("5. View Order Statistics");
        Console.WriteLine("6. Checkout");
        Console.WriteLine("7. Exit");
        Console.WriteLine();
    }
 
    //Asks for a menu option and keeps asking until the answer is 1 through 7
    public static int ReadMenuChoice()
    {
        int menuChoice;
 
        Console.Write("Choose an option: ");
        while (!int.TryParse(Console.ReadLine(), out menuChoice) || menuChoice < 1 || menuChoice > 7)
        {
            Console.WriteLine("Invalid option. Please enter a number from 1 to 7.");
            Console.Write("Choose an option: ");
        }
 
        return menuChoice;
    }
 
    //displays every movie and every format from the collections
    public static void DisplayAllMovies(List<Movie> movies)
    {
        Console.WriteLine();
 
        foreach (Movie movie in movies)
        {
            Console.WriteLine($"{movie.MovieId}. {movie.Title} | {movie.Genre}");
 
            foreach (MovieOption option in movie.Options)
            {
                Console.WriteLine($"   {option.Format} ${option.Price:F2} {option.AvailableSeats} seats");
            }
 
            Console.WriteLine();
        }
    }
 
    //Uses LINQ to find the movies that offer the requested format, sorted by that format's price
    public static void SearchMoviesByFormat(List<Movie> movies)
    {
        Console.Write("Enter format (2D, 3D, IMAX): ");
        string format = Console.ReadLine() ?? "";
        format = format.Trim().ToUpper();
 
        List<Movie> matchingMovies = movies
            .Where(movie => movie.Options.Any(option => option.Format.ToUpper() == format))
            .OrderBy(movie => movie.Options.First(option => option.Format.ToUpper() == format).Price)
            .ToList();
 
        Console.WriteLine();
 
        if (matchingMovies.Count == 0)
        {
            Console.WriteLine($"No movies are available in {format}.");
            return;
        }
 
        Console.WriteLine($"Movies Available in {format}:");
 
        foreach (Movie movie in matchingMovies)
        {
            MovieOption option = movie.Options.First(o => o.Format.ToUpper() == format);
            Console.WriteLine($"{movie.Title} ${option.Price:F2}");
        }
    }
 
    //Asks the user to pick a movie by ID and keeps asking until the ID is in the collection
    public static int GetMovieSelection(List<Movie> movies)
    {
        int movieSelection;
 
        Console.Write("Enter the Movie ID: ");
        while (!int.TryParse(Console.ReadLine(), out movieSelection) || !movies.Any(movie => movie.MovieId == movieSelection))
        {
            Console.WriteLine("Invalid selection. Please enter a Movie ID from the list.");
            Console.Write("Enter the Movie ID: ");
        }
 
        return movieSelection;
    }
 
    //ask the user howmany tickets they want to buy and returns the number of tickets
    public static int ReadTicketQuantity(int availableSeats)
    {
        int ticketQuantity;
 
        Console.Write("How many tickets would you like to buy? ");
        while (!int.TryParse(Console.ReadLine(), out ticketQuantity) || ticketQuantity < 1 || ticketQuantity > availableSeats)
        {
            Console.WriteLine($"Invalid quantity. Please enter a number from 1 to {availableSeats}.");
            Console.Write("How many tickets would you like to buy? ");
        }
 
        return ticketQuantity;
    }
 
    //Walks the user through a purchase and reduces the seats for the chosen format only
    public static void PurchaseTickets(List<Movie> movies, List<TicketOrder> orders)
    {
        DisplayAllMovies(movies);
 
        int movieSelection = GetMovieSelection(movies);
        Movie? selectedMovie = movies.FirstOrDefault(movie => movie.MovieId == movieSelection);
 
        if (selectedMovie == null)
        {
            Console.WriteLine("That movie could not be found.");
            return;
        }
 
        Console.WriteLine();
        Console.WriteLine(selectedMovie.Title);
 
        for (int i = 0; i < selectedMovie.Options.Count; i++)
        {
            MovieOption listedOption = selectedMovie.Options[i];
            Console.WriteLine($"{i + 1}. {listedOption.Format} ${listedOption.Price:F2} {listedOption.AvailableSeats} seats");
        }
 
        int formatChoice;
 
        Console.Write("Choose a format: ");
        while (!int.TryParse(Console.ReadLine(), out formatChoice) || formatChoice < 1 || formatChoice > selectedMovie.Options.Count)
        {
            Console.WriteLine($"Invalid selection. Please enter a number from 1 to {selectedMovie.Options.Count}.");
            Console.Write("Choose a format: ");
        }
 
        MovieOption selectedOption = selectedMovie.Options[formatChoice - 1];
 
        if (selectedOption.AvailableSeats < 1)
        {
            Console.WriteLine("Sorry, that format is sold out.");
            return;
        }
 
        int ticketQuantity = ReadTicketQuantity(selectedOption.AvailableSeats);
        double subtotal = CalculateTotal(selectedOption.Price, ticketQuantity);
 
        TicketOrder order = new TicketOrder();
        order.OrderId = orders.Count + 1;
        order.Movie = selectedMovie;
        order.Option = selectedOption;
        order.Quantity = ticketQuantity;
        order.Subtotal = subtotal;
        orders.Add(order);
 
        selectedOption.AvailableSeats = selectedOption.AvailableSeats - ticketQuantity;
 
        Console.WriteLine();
        Console.WriteLine($"Order #{order.OrderId} successfully added.");
        Console.WriteLine($"{order.Movie.Title} - {order.Option.Format}");
        Console.WriteLine($"Quantity: {order.Quantity}");
        Console.WriteLine($"Subtotal: ${order.Subtotal:F2}");
    }
 
    //Displays every order stored during this session
    public static void DisplayOrders(List<TicketOrder> orders)
    {
        Console.WriteLine();
 
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders have been placed yet.");
            return;
        }
 
        Console.WriteLine("========== CURRENT ORDERS ==========");
 
        foreach (TicketOrder order in orders)
        {
            Console.WriteLine($"Order #{order.OrderId}");
            Console.WriteLine($"Movie: {order.Movie.Title}");
            Console.WriteLine($"Format: {order.Option.Format}");
            Console.WriteLine($"Ticket Price: ${order.Option.Price:F2}");
            Console.WriteLine($"Quantity: {order.Quantity}");
            Console.WriteLine($"Subtotal: ${order.Subtotal:F2}");
            Console.WriteLine();
        }
    }
 
    //Uses LINQ to calculate the order statistics
    public static void DisplayStatistics(List<TicketOrder> orders)
    {
        Console.WriteLine();
 
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders have been placed yet.");
            return;
        }
 
        int numberOfOrders = orders.Count;
        int totalTickets = orders.Sum(order => order.Quantity);
        double totalSales = orders.Sum(order => order.Subtotal);
        double averageOrder = orders.Average(order => order.Subtotal);
        TicketOrder largestOrder = orders.OrderByDescending(order => order.Subtotal).First();
 
        var popularFormat = orders
            .GroupBy(order => order.Option.Format)
            .Select(group => new { Format = group.Key, Tickets = group.Sum(order => order.Quantity) })
            .OrderByDescending(group => group.Tickets)
            .First();
 
        Console.WriteLine("========== ORDER STATISTICS ==========");
        Console.WriteLine($"Number of Orders: {numberOfOrders}");
        Console.WriteLine($"Total Tickets Sold: {totalTickets}");
        Console.WriteLine($"Total Ticket Sales: ${totalSales:F2}");
        Console.WriteLine($"Average Order Value: ${averageOrder:F2}");
        Console.WriteLine($"Largest Order: {largestOrder.Movie.Title} - {largestOrder.Option.Format} - ${largestOrder.Subtotal:F2}");
        Console.WriteLine($"Most Popular Format: {popularFormat.Format} - {popularFormat.Tickets} tickets");
        Console.WriteLine();
 
        List<TicketOrder> largeOrders = orders
            .Where(order => order.Subtotal >= 20)
            .OrderByDescending(order => order.Subtotal)
            .ToList();
 
        Console.WriteLine("Orders of $20 or More:");
 
        if (largeOrders.Count == 0)
        {
            Console.WriteLine("None");
            return;
        }
 
        foreach (TicketOrder order in largeOrders)
        {
            Console.WriteLine($"{order.Movie.Title} - {order.Option.Format} - ${order.Subtotal:F2}");
        }
    }
 
    //Adds up every order and returns the receipt totals with the fee and tax
    public static (int TotalTickets, double Subtotal, double ServiceFee, double KansasTax, double FinalTotal) Checkout(List<TicketOrder> orders)
    {
        int totalTickets = orders.Sum(order => order.Quantity);
        double subtotal = orders.Sum(order => order.Subtotal);
 
        double finalTotal = CalculateFinalTotal(
            subtotal,
            out double serviceFee,
            out double tax,
            serviceFeeRate: 0.05,
            taxRate: 0.065);
 
        return (totalTickets, subtotal, serviceFee, tax, finalTotal);
    }
 
    // Return ticket subtotl
 
    public static double CalculateTotal( double ticketPrice, int quantity)
    {
        return ticketPrice * quantity;
 
    }
    
    //Returns the seats left in this format after the tickets in the order
 
    public static int CalculateAvailableSeats(MovieOption option, int quantity)
    {
        return option.AvailableSeats - quantity;
    }
    
    //Calculated the service fee and tax and gives total
 
    public static double CalculateFinalTotal(
        double subtotal,
        out double serviceFee,
        out double tax,
        double serviceFeeRate = 0.05,
        double taxRate = 0.065
    )
    {
        serviceFee = subtotal * serviceFeeRate;
        double taxableAmount = subtotal + serviceFee;
        tax = taxableAmount * taxRate;
        double finalTotal = taxableAmount + tax;
 
        return finalTotal;
        
    }

    //Week 12a Step 5: reads the movies from SQLite and turns each database row into a Movie
    public static List<Movie> LoadMovies(MovieTicketDbContext db)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        // READ database records, including related records.
        // Read from SQLite, including child formats and showtimes; ToList() executes the query.
        List<MovieDb> rows = db.MovieDbs
            .Include(movie => movie.Options)
            .Include(movie => movie.TimeSlots)
            .ToList();

        List<Movie> movies = new List<Movie>();

        foreach (MovieDb row in rows)
        {
            List<MovieOption> options = new List<MovieOption>();

            foreach (MovieDbOption optionRow in row.Options)
            {
                options.Add(new MovieOption(
                    optionRow.Format,
                    optionRow.Price,
                    optionRow.AvailableSeats));
            }

            Movie movie = new Movie(
                row.MovieId,
                row.Title,
                row.Genre,
                options);

            movie.TimeSlots = row.TimeSlots
                .Where(slot => slot.ShowDate == today)
                .OrderBy(slot => slot.StartTime)
                .ToList();

            movies.Add(movie);
        }

        return movies;
    }

    //Turns the four lists from a form into a list of ticket orders.
    //Week 12a: used by ReviewOrder and both PlaceOrder doors; the views now use Model.Orders
    public static List<TicketOrder> BuildOrders(
        List<int> movieId,
        List<string> format,
        List<int> quantity,
        // Fourth list = the selected showtime record for each movie card.
        List<int> timeSlotId,
        // Fifth argument = trusted movie data prepared by the controller (not from browser fields).
        List<Movie> movies)
    {
        // Removed the old CreateMovies() call so new/edited database movies work in checkout.
        List<TicketOrder> orders = new List<TicketOrder>();

        // 1. Never trust the browser: if the four lists do not have the same Count,
        //    return the empty orders list right away.
        if (movieId.Count != format.Count
            || movieId.Count != quantity.Count
            || movieId.Count != timeSlotId.Count)
        {
            return orders;
        }

        // 2. The for loop from the ReviewOrder action
        for (int i = 0; i < movieId.Count; i++)
        {
            // 3. Skip the row when the quantity is 0 or less, the movie is not found,
            //    or the movie has no option with that format.
            if (quantity[i] <= 0) continue;
            Movie? movie = FindMovieById(movies, movieId[i]);
            if (movie == null) continue;
            MovieOption? option = movie.Options.FirstOrDefault(option => option.Format == format[i]);
            if (option == null) continue;

            // Verify this showtime belongs to the selected movie and is scheduled today.
            // Server validation: reject a showtime ID that does not belong to this movie today.
            MovieDbTimeSlot? slot = movie.TimeSlots.FirstOrDefault(s => s.TimeSlotId == timeSlotId[i]);
            if (slot == null) continue;

            double subtotal = option.Price * quantity[i];
            TicketOrder order = new TicketOrder { OrderId = orders.Count + 1, Movie = movie, Option = option, Quantity = quantity[i], Subtotal = subtotal };

            // Save the database key for the next request (hidden input).
            order.TimeSlotId = slot.TimeSlotId;

            // Save customer-readable showtime text separately from its database key.
            order.Showtime = slot.ShowDate.ToString("ddd MMM d") + ", " + slot.StartTime.ToString("h:mm tt");

            orders.Add(order);
        }

        return orders;
    }
}