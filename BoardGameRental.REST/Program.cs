using BoardGameRental.Common;
using BoardGameRental.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
string databasePath = builder.Configuration["DatabasePath"]
    ?? Path.Combine(AppContext.BaseDirectory, "lab3-rental.db");
var connection = new SqliteConnectionStringBuilder
{
    DataSource = databasePath,
    ForeignKeys = true
};

builder.Services.AddDbContext<BoardGameRentalContext>(options =>
    options.UseSqlite(connection.ToString()));
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped(typeof(ICrudServiceAsync<>), typeof(RepositoryCrudService<>));
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<BoardGameRentalContext>();
    await database.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
await app.RunAsync();
