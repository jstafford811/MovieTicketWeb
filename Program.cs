using Microsoft.EntityFrameworkCore;
using MovieTicketWeb.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//Where is the Local Databse

//string databasePath = Path.Combine(builder.Environment.ContentRootPath, "MovieTicket.db");

//how SQLite is to connect 

//string connectionString = "Data Source=" + databasePath;

//how azure sql server is to connect to local data base
string connectionString = builder.Configuration.GetConnectionString("MovieTicketDb");


//Register the context so the controller can request it 
// used Sqlite 
builder.Services.AddDbContext<MovieTicketDbContext>(options =>options.UseSqlServer(connectionString));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme
)
 .AddCookie(options =>
 {
 options.LoginPath = "/Account/Login";
 options.AccessDeniedPath = "/Account/AccessDenied";
 });



var app = builder.Build();

// Create a context at startup and initialize the movie tables.
//Change ev=nviorment to the developer mode
using (var scope = app.Services.CreateScope())
{
 MovieTicketDbContext db =
scope.ServiceProvider.GetRequiredService<MovieTicketDbContext>();
SeedData.Initialize(db);
//
 if (app.Environment.IsDevelopment() &&
 app.Configuration["AdminSetup:Email"] != null)
 {
 AdminSetup.Run(db, app.Configuration);
 }
}



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
