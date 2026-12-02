
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SmartTaskManagement.Data;

namespace SmartTaskManagement.Tests;

public class SqliteDatabaseFixture : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<ApplicationDbContext> _options;

    public SqliteDatabaseFixture()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new ApplicationDbContext(_options);
        context.Database.EnsureCreated();
    }

    public ApplicationDbContext CreateContext()
    {
        return new ApplicationDbContext(_options);
    }

    public async Task ResetAsync()
    {
        await using var context = CreateContext();
        await context.Users.ExecuteDeleteAsync();
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
