
using MovieTicketWeb.Models;

namespace MovieTicketWeb.Data;

// This class initializes the database with our six movies.
public static class SeedData
{
    public static void Initialize(MovieTicketDbContext db)
    {
        // Step 1: Create the database and tables if they don't exist.
        db.Database.EnsureCreated();

        // Step 2: Check whether movies are already saved.
        if (db.MovieDbs.Any())
        {
            return; // Stop here so we don't add duplicate movies.
        }

        // Step 3: Get today's date for our showtimes.
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        // Step 4: Get the six movies from our existing Methods.cs.
        foreach (Movie movie in Methods.CreateMovies())
        {
            // Convert each Movie object into a MovieDb record.
            MovieDb row = new MovieDb();

            row.Title = movie.Title;
            row.Genre = movie.Genre;

            // Step 5: Copy each movie's formats and prices.
            foreach (MovieOption option in movie.Options)
            {
                MovieDbOption optionRow = new MovieDbOption();

                optionRow.Format = option.Format;
                optionRow.Price = option.Price;
                optionRow.AvailableSeats = option.AvailableSeats;

                // Add the format to this movie's child records.
                row.Options.Add(optionRow);
            }

            // Step 6: Give each movie two showtimes per day.
            for (int day = 0; day < 60; day++)
            {
                // First showtime: 2:00 PM.
                MovieDbTimeSlot afternoon = new MovieDbTimeSlot();

                afternoon.ShowDate = today.AddDays(day);
                afternoon.StartTime = new TimeOnly(14, 0);

                row.TimeSlots.Add(afternoon);

                // Second showtime: 7:00 PM.
                MovieDbTimeSlot evening = new MovieDbTimeSlot();

                evening.ShowDate = today.AddDays(day);
                evening.StartTime = new TimeOnly(19, 0);

                row.TimeSlots.Add(evening);
            }

            // Step 7: Add this movie and its related records.
            db.MovieDbs.Add(row);
        }

        // Step 8: Save everything to the SQLite database.
        db.SaveChanges();
    }
}
