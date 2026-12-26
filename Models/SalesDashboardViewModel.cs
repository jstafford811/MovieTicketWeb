namespace MovieTicketWeb.Models;

// Week 16 (AI-assisted feature): everything the Admin Sales Dashboard page shows.
// The controller fills it from the saved orders; the view only displays it.
public class SalesDashboardViewModel
{
    // Header numbers (the same ideas as DisplayStatistics() in the console app)
    public int TotalOrders { get; set; }
    public int TotalTickets { get; set; }
    public double TicketSales { get; set; }      // sum of ticket subtotals, before fee and tax
    public double TotalCollected { get; set; }   // sum of FinalTotal (fee and tax included)
    public double AverageOrder { get; set; }     // average FinalTotal per order

    // Breakdowns, largest first
    public List<SalesLine> ByMovie { get; set; } = new List<SalesLine>();
    public List<SalesLine> ByFormat { get; set; } = new List<SalesLine>();

    // The five newest orders for a quick look
    public List<OrderDb> RecentOrders { get; set; } = new List<OrderDb>();
}

// One row of a breakdown: a movie title or a format, with its tickets and ticket sales.
public class SalesLine
{
    public string Label { get; set; } = "";
    public int Tickets { get; set; }
    public double Revenue { get; set; }
}
