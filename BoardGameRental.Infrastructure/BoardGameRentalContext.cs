using BoardGameRental.Infrastructure.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BoardGameRental.Infrastructure;

public sealed class BoardGameRentalContext : IdentityDbContext<ApplicationUser>
{
    public BoardGameRentalContext(DbContextOptions<BoardGameRentalContext> options) : base(options)
    {
    }

    public DbSet<CatalogItemModel> CatalogItems => Set<CatalogItemModel>();
    public DbSet<BoardGameModel> BoardGames => Set<BoardGameModel>();
    public DbSet<GameExpansionModel> GameExpansions => Set<GameExpansionModel>();
    public DbSet<RentalCustomerModel> RentalCustomers => Set<RentalCustomerModel>();
    public DbSet<RentalCardModel> RentalCards => Set<RentalCardModel>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<CatalogItemModel>(item =>
        {
            item.UseTptMappingStrategy();
            item.ToTable("CatalogItems");
            item.HasKey(record => record.DatabaseId);
            item.HasIndex(record => record.Id).IsUnique();
            item.Property(record => record.Title).HasMaxLength(120).IsRequired();
        });

        builder.Entity<BoardGameModel>().ToTable("BoardGames");
        builder.Entity<GameExpansionModel>(expansion =>
        {
            expansion.ToTable("GameExpansions");
            // Одна настільна гра може мати кілька доповнень.
            expansion.HasOne(item => item.BaseGame)
                .WithMany(game => game.Expansions)
                .HasForeignKey(item => item.BaseGameId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RentalCustomerModel>(customer =>
        {
            customer.ToTable("RentalCustomers");
            customer.HasKey(record => record.DatabaseId);
            customer.HasIndex(record => record.Id).IsUnique();
            customer.HasIndex(record => record.MemberNumber).IsUnique();
            customer.Property(record => record.FullName).HasMaxLength(100).IsRequired();
            customer.Property(record => record.Email).HasMaxLength(140).IsRequired();
            customer.Property(record => record.MemberNumber).HasMaxLength(24).IsRequired();
            // Картка використовує ключ клієнта як свій PK і FK.
            customer.HasOne(record => record.Card)
                .WithOne(card => card.Customer)
                .HasForeignKey<RentalCardModel>(card => card.CustomerId);
        });

        builder.Entity<RentalCardModel>(card =>
        {
            card.ToTable("RentalCards");
            card.HasKey(record => record.CustomerId);
            card.Property(record => record.PickupPoint).HasMaxLength(80).IsRequired();
        });
    }
}
