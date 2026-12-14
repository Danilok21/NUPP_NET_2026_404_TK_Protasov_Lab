using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BoardGameRental.Infrastructure;

public sealed class BoardGameRentalContextFactory : IDesignTimeDbContextFactory<BoardGameRentalContext>
{
    public BoardGameRentalContext CreateDbContext(string[] args) =>
        Open(args.Length == 0 ? "lab3-rental.db" : args[0]);

    public static BoardGameRentalContext Open(string path)
    {
        var connection = new SqliteConnectionStringBuilder { DataSource = path, ForeignKeys = true };
        var options = new DbContextOptionsBuilder<BoardGameRentalContext>()
            .UseSqlite(connection.ToString())
            .Options;
        return new BoardGameRentalContext(options);
    }
}
