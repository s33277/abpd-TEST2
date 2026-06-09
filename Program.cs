using APBD_Test2.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// PHASE 1: ADD SERVICES TO THE CONTAINER (Dependency Injection)
// =========================================================================

// 1. Add Controllers to handle HTTP requests
builder.Services.AddControllers();

// 2. Configure Swagger/OpenAPI (Great for testing your endpoints in the browser)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Register your Entity Framework DbContext
// This connects your AppDbContext to the SQL Server using the connection string from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Register Custom Services / Repositories (If applicable)
// Use AddScoped for services that interact with the database.
// Example: builder.Services.AddScoped<IRacerService, RacerService>();

var app = builder.Build();

// =========================================================================
// PHASE 2: CONFIGURE THE HTTP REQUEST PIPELINE (Middleware)
// =========================================================================

// 1. Exception Handling & Swagger (Usually dev-only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2. Redirect HTTP requests to secure HTTPS
app.UseHttpsRedirection();

// 5. Authorization (What are you allowed to do?)
app.UseAuthorization();

// 6. Map Controller Routes
app.MapControllers();

app.Run();

//Run your first database migration commands (dotnet ef migrations add InitialCreate followed by dotnet ef database update) to establish the database and deploy your seed data.  