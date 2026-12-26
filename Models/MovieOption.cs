// One viewing option (format, price, and seats) for a movie
public class MovieOption
{
    public string Format { get; set; } = "";
    public double Price { get; set; }
    public int AvailableSeats { get; set; }

    // Empty constructor: CreateMovies() still uses new MovieOption { ... }
    public MovieOption()
    {
    }

    // Week 12a constructor: LoadMovies() builds an option from a MovieDbOption row
    public MovieOption(
        string format,
        double price,
        int availableSeats)
    {
        Format = format;
        Price = price;
        AvailableSeats = availableSeats;
    }
}
