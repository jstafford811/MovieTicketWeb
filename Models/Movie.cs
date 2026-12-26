using System.Collections.Generic;

using MovieTicketWeb.Models;
 
// One movie, which holds a nested list of its viewing options
public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; } = "";
    public string Genre { get; set; } = "";
    public List<MovieOption> Options { get; set; } = new List<MovieOption>();
    public List<MovieDbTimeSlot> TimeSlots { get; set; } = new List<MovieDbTimeSlot>();

    // Empty constructor: CreateMovies() and TicketOrder still use new Movie()
    public Movie()
    {
    }

    // Week 12a constructor: LoadMovies() builds a Movie from a database row
    public Movie(
        int movieId,
        string title,
        string genre,
        List<MovieOption> options)
    {
        MovieId = movieId;
        Title = title;
        Genre = genre;
        Options = options;
        TimeSlots = new List<MovieDbTimeSlot>();
    }
}