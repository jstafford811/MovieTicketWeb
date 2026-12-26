using System.ComponentModel.DataAnnotations; // [Key]

namespace MovieTicketWeb.Models;

// HW5: the Order Database, built the same way as MovieDb.cs.
// OrderDb = one paid order (the header). OrderDbItem = one ticket line of that order.
public class OrderDb
{
    [Key]
    public int OrderId { get; set; }            // primary key = the receipt number

    public DateTime OrderDate { get; set; }     // when Pay was accepted

    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    public string CardLastFour { get; set; } = ""; // only the last 4 digits. Never the card number or the CVV.

    // The receipt totals, copied from Methods.Checkout() at the moment of payment.
    public int TotalTickets { get; set; }

    public double Subtotal { get; set; }

    public double ServiceFee { get; set; }

    public double KansasTax { get; set; }

    public double FinalTotal { get; set; }

    // One order has many ticket lines: a child table, linked by OrderId.
    public List<OrderDbItem> Items { get; set; } = new List<OrderDbItem>();
}

// One ticket line of an order. Everything is COPIED at the moment of sale (a snapshot),
// so the receipt stays the same even if the movie, showtime, or price changes later.
public class OrderDbItem
{
    [Key]
    public int ItemId { get; set; }             // primary key of the line

    public int OrderId { get; set; }            // foreign key: which order this line belongs to

    public string MovieTitle { get; set; } = ""; // the title as it was sold

    public int TimeSlotId { get; set; }         // which showtime (key of a MovieDbTimeSlots row)

    public string Showtime { get; set; } = "";  // the showtime as text, for example Tue Nov 10, 2:00 PM

    public string Format { get; set; } = "";    // 2D, 3D, or IMAX

    public double UnitPrice { get; set; }       // price of one ticket when it was sold

    public int Quantity { get; set; }           // how many tickets

    public double Subtotal { get; set; }        // UnitPrice x Quantity
}
