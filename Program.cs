using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


var conn = new SqlConnection(
    builder.Configuration.GetConnectionString("DefaultConnection"));

try
    {
    conn.Open();
    Console.WriteLine("SQL Connection Successful");
    }
catch (Exception ex)
    {
    Console.WriteLine($"Connection failed: {ex.Message}");
    }

app.Run();
