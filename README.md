# Movie Ticketing Systetm

# MovieTicketWeb

MovieTicketWeb is a full-stack movie ticket booking application for a theater specializing in anime films. Customers can browse the current lineup, choose a format and showtime, and complete an order from their browser. Theater staff manage movies, orders and user accounts through a separate set of protected admin pages.

The application follows the Software as a Service (SaaS) model: it is hosted in the cloud and used entirely through the browser, with nothing for customers to install or maintain. I built it with ASP.NET Core MVC, Entity Framework Core and Azure as the semester project for MIS 555 at Kansas State University.

## Contents

- [Features](#features)
- [Technology](#technology)
- [Architecture](#architecture)
- [Order Workflow](#order-workflow)
- [Data Model](#data-model)
- [Security](#security)
- [Getting Started](#getting-started)
- [Deployment](#deployment)
- [Disclaimer](#disclaimer)

## Features

### Customer experience

- **Movie catalog:** Each film is listed with its poster, genre, available formats, prices and showtimes.
- **Flexible ordering:** Customers can order up to 10 tickets per movie, in 2D, 3D or IMAX where offered, and can include several movies in one order.
- **Order review:** Line items, subtotal, Kansas sales tax and the final total are shown before payment.
- **Accounts:** Visitors can browse freely, then sign up or log in to check out.
- **Receipts:** Every completed order is saved and receives an order number and receipt.

### Administration

- **Movie management:** Add or remove movies, formats and showtimes.
- **Order management:** View every saved order and its line items.
- **User management:** View registered accounts and change user roles.

## Technology

| Component | Technology | Purpose |
|---|---|---|
| Language | C# | Application logic |
| Web framework | ASP.NET Core MVC | Routing, controllers, model binding and validation |
| User interface | Razor views, CSS, JavaScript | Server-rendered pages |
| Data access | Entity Framework Core | Maps C# classes to database tables |
| Local database | SQLite | Lightweight storage used in early development |
| Production database | Azure SQL | Managed cloud database |
| Hosting | Azure App Service | Runs the live application |

## Architecture

The project uses the Model-View-Controller (MVC) pattern, which keeps data, presentation and request handling separate so that each can be changed without rewriting the others.

- **Models** define the application's data, along with view models that limit each form to the fields it needs.
- **Views** are Razor pages that share a common layout.
- **Controllers** receive requests, apply the business logic and choose the response.

Controllers receive the database context through dependency injection rather than creating their own connections.

```
MovieTicketWeb/
├── Controllers/   # Handles order, account and admin requests
├── Data/          # Database context and startup seed data
├── Models/        # Entities and view models
├── Views/         # Razor pages and shared layout
├── wwwroot/       # CSS, JavaScript and images
└── Program.cs     # Service registration, request pipeline and routing
```

## Order Workflow

1. **Select:** The customer chooses formats, showtimes and ticket quantities on the home page.
2. **Review:** The server calculates the subtotal, tax and total, then displays them for confirmation.
3. **Authenticate:** Guests are asked to log in or create an account before paying.
4. **Pay:** The server validates the payment form and returns clear error messages if anything is missing or invalid.
5. **Confirm:** The order is saved, and the customer is redirected to a receipt.

The final step uses the POST-Redirect-GET pattern, so refreshing the receipt page does not submit the order a second time.

## Data Model

| Entity | Description | Relationship |
|---|---|---|
| Movie | A film in the current lineup | Has many format options and time slots |
| Order | Customer, date, subtotal, tax and total | Has many order items |
| Order item | Title, format, showtime, quantity and price | Belongs to one order |
| User | Email, hashed password and role | Assigned the Customer or Admin role |

Each order item stores its own copy of the movie title, format and price at the time of purchase. Past receipts therefore remain accurate even if a price changes or a movie is later removed.

## Security

- **Password protection:** Passwords are hashed before storage and are never saved as plain text.
- **Role-based access:** Admin pages are available only to accounts with the Admin role.
- **Controlled role assignment:** The server gives every new account the Customer role, so users cannot grant themselves admin access at sign-up.
- **Request verification:** Antiforgery tokens protect form submissions from cross-site request forgery.
- **Server-side validation:** Input is checked on the server, since browser checks can be bypassed.
- **Secret management:** Connection strings are kept out of source control.

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- Access to a SQL Server or Azure SQL database

### Installation

1. Clone the repository and open the project folder:

   ```bash
   git clone <your-repo-url>
   cd MovieTicketWeb
   ```

2. Store your database connection string with .NET user secrets:

   ```bash
   dotnet user-secrets set "ConnectionStrings:<YourConnectionName>" "<your-connection-string>"
   ```

3. Start the application:

   ```bash
   dotnet run
   ```

4. Open the local URL shown in the terminal.

If the movie table is empty at startup, the application adds a sample lineup automatically.

## Deployment

The live application runs on Azure App Service and stores its data in Azure SQL. In production, the connection string comes from the App Service configuration instead of the source code. Firewall rules on the database server must allow the web app to connect.

## Disclaimer

This project was created for educational purposes. Payments are simulated and no cards are charged, so please do not enter real payment information.
