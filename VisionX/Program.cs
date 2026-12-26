using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.EntityFrameworkCore;
using VisionX.Data;
using VisionX.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<ServicesService>();
builder.Services.AddScoped<PatientService>();
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<InvoiceService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<PageRowsService>();
builder.Services.AddScoped<PatientRowsService>();
builder.Services.AddScoped<EmployeeService>();

// The data lives in a local SQLite file, so no database server is needed.
string dbPath = Path.Combine(builder.Environment.ContentRootPath, "visionx.db");
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlite($"Data Source={dbPath}")
);

// Don't log every database command.
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);

var app = builder.Build();

// Create the database with the sample data on first run. Delete visionx.db to start over.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
    