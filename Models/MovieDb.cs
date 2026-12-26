using System.ComponentModel.DataAnnotations;

namespace MovieTicketWeb.Models;


public class MovieDb
{
    [Key]

    public int MovieId { get; set; }


    public string Title { get; set; } = "";

    public string Genre { get; set; } = "";

    //Navigation object/property
    public List<MovieDbOption> Options { get; set; } = new List<MovieDbOption>();
    public List<MovieDbTimeSlot> TimeSlots { get; set; } = new List<MovieDbTimeSlot>();
}

public class MovieDbOption
{
    [Key]

    public int OptionId { get; set; }

    public int MovieId { get; set; }

    public string Format { get; set; } = "";

    public double Price { get; set; }

    public int AvailableSeats { get; set; }

}

public class MovieDbTimeSlot
{
    [Key]

    public int TimeSlotId { get; set; }

    public int MovieId { get; set; }

    public DateOnly ShowDate { get; set; }

    public TimeOnly StartTime { get; set; }

}