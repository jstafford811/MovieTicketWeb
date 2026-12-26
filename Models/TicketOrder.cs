// One ticket purchase made during this session
public class TicketOrder
{
    public int OrderId { get; set; }
    public Movie Movie { get; set; } = new Movie();
    public MovieOption Option { get; set; } = new MovieOption();
    public int Quantity { get; set; }
    public double Subtotal { get; set; }

    // Week 12a: the showtime the customer picked
    public int TimeSlotId { get; set; }   // database key
    public string Showtime { get; set; } = ""; // readable date/time
}
