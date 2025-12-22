using Microsoft.EntityFrameworkCore;
using CodingTestV3.Api;
using CodingTestV3.Api.Interfaces;
using CodingTestV3.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var projectRoot = AppContext.BaseDirectory;

projectRoot = Path.GetFullPath(Path.Combine(projectRoot, "..", "..", ".."));

var databaseFolder = Path.Combine(projectRoot, "Database");
var dbPath = Path.Combine(databaseFolder, "orders.db");

if (!Directory.Exists(databaseFolder))
{
    Directory.CreateDirectory(databaseFolder);
}

var dbExists = File.Exists(dbPath);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ICsvImportService, CsvImportService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy
                .WithOrigins("http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
     if (!dbExists)
     { 
        db.Database.Migrate();
     }
     
    if (!db.Orders.Any())
    {
        var importer = scope.ServiceProvider.GetRequiredService<CsvImportService>();
        await importer.ImportOrdersAsync();
        await importer.ImportProductsAsync();
        }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
