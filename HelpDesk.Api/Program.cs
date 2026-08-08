using HelpDesk.Api.Data;
using HelpDesk.Api.Middleware;
using HelpDesk.Api.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=(localdb)\\mssqllocaldb;Database=HelpDeskDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

// Auto-detect if SQL Server / LocalDB is reachable on host environment
bool isSqlServerAvailable = false;
try
{
    using (var testConn = new SqlConnection(connectionString))
    {
        testConn.Open();
        isSqlServerAvailable = true;
    }
}
catch
{
    isSqlServerAvailable = false;
}

if (isSqlServerAvailable)
{
    Console.WriteLine("[Database] Using SQL Server provider.");
    builder.Services.AddDbContext<HelpDeskDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    Console.WriteLine("[Database] SQL Server not detected on host. Falling back to EF Core InMemory database.");
    builder.Services.AddDbContext<HelpDeskDbContext>(options =>
        options.UseInMemoryDatabase("HelpDeskDb"));
}

// Register Repository DI
builder.Services.AddScoped<ITicketRepository, TicketRepository>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "HelpDesk API",
        Version = "v1",
        Description = "ASP.NET Core .NET 8 RESTful API for Help Desk Ticket Management System"
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Enable Global Exception Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HelpDesk API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Ensure Database & Seed Data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<HelpDeskDbContext>();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
