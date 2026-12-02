
using Microsoft.EntityFrameworkCore;
using SmartTaskManagement.Models;
using SmartTaskManagement.Repositories;

namespace SmartTaskManagement.Tests.Repositories;

public class UserRepositoryTests : IClassFixture<SqliteDatabaseFixture>
{
    private readonly SqliteDatabaseFixture _fixture;

    public UserRepositoryTests(SqliteDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    // 1. Add user
    [Fact]
    public async Task AddAsync_ShouldSaveUser()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await repository.AddAsync(user);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);

        var savedUser = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        Assert.NotNull(savedUser);
        Assert.Equal("Harini", savedUser.FirstName);
        Assert.Equal("harini@test.com", savedUser.Email);
    }

    // 2. Get all users
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUsers()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var users = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Harini",
                LastName = "G",
                Email = "harini@test.com",
                CreatedAtUtc = new DateTime(2026, 1, 2),
                UpdatedAtUtc = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Priya",
                LastName = "S",
                Email = "priya@test.com",
                CreatedAtUtc = new DateTime(2026, 1, 1),
                UpdatedAtUtc = DateTime.UtcNow
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Priya", result.First().FirstName);
        Assert.Equal("Harini", result.Last().FirstName);
    }

    // 3. Get all users when database is empty
    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoUsersExist()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    // 4. Get user by existing ID
    [Fact]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByIdAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal("Harini", result.FirstName);
        Assert.Equal("harini@test.com", result.Email);
    }

    // 5. Get user by non-existing ID
    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await repository.GetByIdAsync(nonExistingId);

        // Assert
        Assert.Null(result);
    }

    // 6. Get user by existing email
    [Fact]
    public async Task GetByEmailAsync_ShouldReturnUser_WhenEmailExists()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.GetByEmailAsync("harini@test.com");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal("Harini", result.FirstName);
        Assert.Equal("harini@test.com", result.Email);
    }

    // 7. Get user by non-existing email
    [Fact]
    public async Task GetByEmailAsync_ShouldReturnNull_WhenEmailDoesNotExist()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        // Act
        var result = await repository.GetByEmailAsync("unknown@test.com");

        // Assert
        Assert.Null(result);
    }

    // 8. Update existing user
    [Fact]
    public async Task UpdateAsync_ShouldUpdateExistingUser()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        var updatedUser = new User
        {
            Id = user.Id,
            FirstName = "Harini Updated",
            LastName = "Gunasekarapandian",
            Email = "harini.updated@test.com",
            PasswordHash = "updated-hash",
            Role = user.Role,
            CreatedAtUtc = user.CreatedAtUtc,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await repository.UpdateAsync(updatedUser);

        // Assert
        Assert.True(result);

        var savedUser = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        Assert.NotNull(savedUser);
        Assert.Equal("Harini Updated", savedUser.FirstName);
        Assert.Equal("Gunasekarapandian", savedUser.LastName);
        Assert.Equal("harini.updated@test.com", savedUser.Email);
        Assert.Equal("updated-hash", savedUser.PasswordHash);
    }

    // 9. Update non-existing user
    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        // Act
        var result = await repository.UpdateAsync(user);

        // Assert
        Assert.False(result);
    }

    // 10. Delete existing user
    [Fact]
    public async Task DeleteAsync_ShouldDeleteExistingUser()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        // Act
        var result = await repository.DeleteAsync(user.Id);

        // Assert
        Assert.True(result);

        var deletedUser = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        Assert.Null(deletedUser);
    }

    // 11. Delete non-existing user
    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var nonExistingId = Guid.NewGuid();

        // Act
        var result = await repository.DeleteAsync(nonExistingId);

        // Assert
        Assert.False(result);
    }

    // 12. Add user with duplicate email
    [Fact]
    public async Task AddAsync_ShouldRejectDuplicateEmail()
    {
        // Arrange
        await _fixture.ResetAsync();

        await using var context = _fixture.CreateContext();
        var repository = new UserRepository(context);

        var firstUser = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var duplicateUser = new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Priya",
            LastName = "S",
            Email = "harini@test.com",
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        await repository.AddAsync(firstUser);

        // Act and Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            async () => await repository.AddAsync(duplicateUser));
    }
}
