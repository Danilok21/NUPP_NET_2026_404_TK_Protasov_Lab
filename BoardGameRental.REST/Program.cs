using BoardGameRental.Common;
using BoardGameRental.Infrastructure;
using BoardGameRental.Infrastructure.Models;
using BoardGameRental.REST.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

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
builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 10;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<BoardGameRentalContext>()
    .AddUserManager<RentalUserManager>();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(RentalRoles.SignedInMember, policy => policy
        .AddAuthenticationSchemes(IdentityConstants.BearerScheme)
        .RequireRole(RentalRoles.Member, RentalRoles.Staff, RentalRoles.Admin))
    .AddPolicy(RentalRoles.ManageCatalog, policy => policy
        .AddAuthenticationSchemes(IdentityConstants.BearerScheme)
        .RequireRole(RentalRoles.Staff, RentalRoles.Admin))
    .AddPolicy(RentalRoles.DeleteRecords, policy => policy
        .AddAuthenticationSchemes(IdentityConstants.BearerScheme)
        .RequireRole(RentalRoles.Admin));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Вставте accessToken із відповіді POST /auth/login."
    });
    options.OperationFilter<BearerSwaggerFilter>();
});

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var database = scope.ServiceProvider.GetRequiredService<BoardGameRentalContext>();
    await database.Database.MigrateAsync();
    await IdentitySetup.SeedAsync(scope.ServiceProvider, app.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapGroup("/auth").MapIdentityApi<ApplicationUser>();
app.MapControllers();
await app.RunAsync();
