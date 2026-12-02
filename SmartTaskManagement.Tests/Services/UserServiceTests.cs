
using Moq;
using SmartTaskManagement.DTOs.User;
using SmartTaskManagement.Enums;
using SmartTaskManagement.Interfaces.Repositories;
using SmartTaskManagement.Models;
using SmartTaskManagement.Services;

namespace SmartTaskManagement.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _mockRepository;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _mockRepository = new Mock<IUserRepository>();
        _userService = new UserService(_mockRepository.Object);
    }

    // ==========================================
    // GET ALL USERS
    // ==========================================

    // 1. Get all users
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllUsers()
    {
        // Arrange
        var users = new List<User>
        {
            CreateTestUser(),
            new User
            {
                Id = Guid.NewGuid(),
                FirstName = "Priya",
                LastName = "S",
                Email = "priya@test.com",
                Role = UserRole.Employee
            }
        };

        _mockRepository
            .Setup(repo => repo.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(users);

        // Act
        var result = await _userService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Harini", result.First().FirstName);
        Assert.Equal("Priya", result.Last().FirstName);

        _mockRepository.Verify(
            repo => repo.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 2. Get all users when no users exist
    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyCollection_WhenNoUsersExist()
    {
        // Arrange
        _mockRepository
            .Setup(repo => repo.GetAllAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());

        // Act
        var result = await _userService.GetAllAsync();

        // Assert
        Assert.Empty(result);

        _mockRepository.Verify(
            repo => repo.GetAllAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // ==========================================
    // GET USER BY ID
    // ==========================================

    // 3. Get user by existing ID
    [Fact]
    public async Task GetByIdAsync_ShouldReturnUser_WhenUserExists()
    {
        // Arrange
        var user = CreateTestUser();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        // Act
        var result = await _userService.GetByIdAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal(user.FirstName, result.FirstName);
        Assert.Equal(user.LastName, result.LastName);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal(user.Role, result.Role);

        _mockRepository.Verify(
            repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 4. Get user by non-existing ID
    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetByIdAsync(userId);

        // Assert
        Assert.Null(result);
    }

    // 5. Repository exception while getting user
    [Fact]
    public async Task GetByIdAsync_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                userId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _userService.GetByIdAsync(userId));

        Assert.Equal("Database error", exception.Message);
    }

    // ==========================================
    // CREATE USER
    // ==========================================

    // 6. Create user successfully
    [Fact]
    public async Task CreateAsync_ShouldCreateUserSuccessfully()
    {
        // Arrange
        var request = CreateUserRequest();

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns((User user, CancellationToken _) =>
                Task.FromResult(user));

        // Act
        var result = await _userService.CreateAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Harini", result.FirstName);
        Assert.Equal("G", result.LastName);
        Assert.Equal("harini@test.com", result.Email);
        Assert.Equal(UserRole.Employee, result.Role);

        _mockRepository.Verify(
            repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 7. Trim first name and last name
    [Fact]
    public async Task CreateAsync_ShouldTrimFirstNameAndLastName()
    {
        // Arrange
        var request = CreateUserRequest();
        request.FirstName = "  Harini  ";
        request.LastName = "  G  ";

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns((User user, CancellationToken _) =>
                Task.FromResult(user));

        // Act
        var result = await _userService.CreateAsync(request);

        // Assert
        Assert.Equal("Harini", result.FirstName);
        Assert.Equal("G", result.LastName);
    }

    // 8. Normalize email
    [Fact]
    public async Task CreateAsync_ShouldNormalizeEmail()
    {
        // Arrange
        var request = CreateUserRequest();
        request.Email = "  HARINI@TEST.COM  ";

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                "harini@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns((User user, CancellationToken _) =>
                Task.FromResult(user));

        // Act
        var result = await _userService.CreateAsync(request);

        // Assert
        Assert.Equal("harini@test.com", result.Email);

        _mockRepository.Verify(
            repo => repo.GetByEmailAsync(
                "harini@test.com", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 9. Hash password
    [Fact]
    public async Task CreateAsync_ShouldHashPassword()
    {
        // Arrange
        var request = CreateUserRequest();
        User? savedUser = null;

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>(
                (user, _) => savedUser = user)
            .Returns((User user, CancellationToken _) =>
                Task.FromResult(user));

        // Act
        await _userService.CreateAsync(request);

        // Assert
        Assert.NotNull(savedUser);
        Assert.NotEqual(request.Password, savedUser.PasswordHash);

        Assert.True(
            BCrypt.Net.BCrypt.Verify(
                request.Password, savedUser.PasswordHash));
    }

    // 10. Reject duplicate email
    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenEmailAlreadyExists()
    {
        // Arrange
        var request = CreateUserRequest();
        var existingUser = CreateTestUser();

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                "harini@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        // Act & Assert
        var exception =
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _userService.CreateAsync(request));

        Assert.Equal(
            "A user with this email address already exists.",
            exception.Message);

        _mockRepository.Verify(
            repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // 11. Repository exception while creating user
    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenRepositoryAddFails()
    {
        // Arrange
        var request = CreateUserRequest();

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.AddAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Insert failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _userService.CreateAsync(request));

        Assert.Equal("Insert failed", exception.Message);
    }

    // ==========================================
    // UPDATE USER
    // ==========================================

    // 12. Update existing user
    [Fact]
    public async Task UpdateAsync_ShouldUpdateUserSuccessfully()
    {
        // Arrange
        var user = CreateTestUser();
        var request = CreateUpdateRequest();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Harini Updated", result.FirstName);
        Assert.Equal("Gunasekarapandian", result.LastName);
        Assert.Equal("updated@test.com", result.Email);

        _mockRepository.Verify(
            repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 13. Update non-existing user
    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = CreateUpdateRequest();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.UpdateAsync(userId, request);

        // Assert
        Assert.Null(result);

        _mockRepository.Verify(
            repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);

        _mockRepository.Verify(
            repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // 14. Keep existing role when new role is null
    [Fact]
    public async Task UpdateAsync_ShouldKeepExistingRole_WhenRoleIsNull()
    {
        // Arrange
        var user = CreateTestUser();
        var originalRole = user.Role;
        var request = CreateUpdateRequest();
        request.Role = null;

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(originalRole, result.Role);
    }

    // 15. Hash new password
    [Fact]
    public async Task UpdateAsync_ShouldHashNewPassword_WhenPasswordIsProvided()
    {
        // Arrange
        var user = CreateTestUser();
        var request = CreateUpdateRequest();
        request.Password = "NewPassword@123";

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.NotNull(result);

        Assert.True(
            BCrypt.Net.BCrypt.Verify(
                "NewPassword@123", user.PasswordHash));
    }

    // 16. Keep existing password when new password is null
    [Fact]
    public async Task UpdateAsync_ShouldKeepExistingPassword_WhenPasswordIsNull()
    {
        // Arrange
        var user = CreateTestUser();
        user.PasswordHash = "existing-hash";

        var request = CreateUpdateRequest();
        request.Password = null;

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.Equal("existing-hash", user.PasswordHash);
    }

    // 17. Reject email belonging to another user
    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenEmailBelongsToAnotherUser()
    {
        // Arrange
        var user = CreateTestUser();
        var anotherUser = CreateTestUser();

        var request = CreateUpdateRequest();
        request.Email = "another@test.com";

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                "another@test.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(anotherUser);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _userService.UpdateAsync(user.Id, request));

        _mockRepository.Verify(
            repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // 18. Allow user to keep their own email
    [Fact]
    public async Task UpdateAsync_ShouldAllowSameEmail_WhenUserKeepsOwnEmail()
    {
        // Arrange
        var user = CreateTestUser();
        var request = CreateUpdateRequest();
        request.Email = user.Email;

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                user.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Email, result.Email);

        _mockRepository.Verify(
            repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 19. Repository exception while updating
    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenRepositoryUpdateFails()
    {
        // Arrange
        var user = CreateTestUser();
        var request = CreateUpdateRequest();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Update failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _userService.UpdateAsync(user.Id, request));

        Assert.Equal("Update failed", exception.Message);
    }

    // ==========================================
    // DELETE USER
    // ==========================================

    // 20. Delete existing user
    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenUserIsDeleted()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockRepository
            .Setup(repo => repo.DeleteAsync(
                userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.DeleteAsync(userId);

        // Assert
        Assert.True(result);

        _mockRepository.Verify(
            repo => repo.DeleteAsync(
                userId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    // 21. Delete non-existing user
    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockRepository
            .Setup(repo => repo.DeleteAsync(
                userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act
        var result = await _userService.DeleteAsync(userId);

        // Assert
        Assert.False(result);
    }

    // 22. Repository exception while deleting
    [Fact]
    public async Task DeleteAsync_ShouldThrowException_WhenRepositoryFails()
    {
        // Arrange
        var userId = Guid.NewGuid();

        _mockRepository
            .Setup(repo => repo.DeleteAsync(
                userId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Delete failed"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _userService.DeleteAsync(userId));

        Assert.Equal("Delete failed", exception.Message);
    }

    // ==========================================
    // ADDITIONAL EDGE CASES
    // ==========================================

    // 23. Keep existing password when new password is whitespace
    [Fact]
    public async Task UpdateAsync_ShouldKeepExistingPassword_WhenPasswordIsWhitespace()
    {
        // Arrange
        var user = CreateTestUser();
        var originalPasswordHash = user.PasswordHash;

        var request = CreateUpdateRequest();
        request.Password = "   ";

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.Equal(originalPasswordHash, user.PasswordHash);
    }

    // 24. Update UpdatedAtUtc
    [Fact]
    public async Task UpdateAsync_ShouldUpdateUpdatedAtUtc()
    {
        // Arrange
        var user = CreateTestUser();
        var oldUpdatedAt = user.UpdatedAtUtc;

        var request = CreateUpdateRequest();

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(
                user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mockRepository
            .Setup(repo => repo.GetByEmailAsync(
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _mockRepository
            .Setup(repo => repo.UpdateAsync(
                It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.UpdateAsync(user.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.UpdatedAtUtc >= oldUpdatedAt);
    }

    // ==========================================
    // HELPER METHODS
    // ==========================================

    private static User CreateTestUser()
    {
        return new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            PasswordHash = "existing-hash",
            Role = UserRole.Employee,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    private static CreateUserDto CreateUserRequest()
    {
        return new CreateUserDto
        {
            FirstName = "Harini",
            LastName = "G",
            Email = "harini@test.com",
            Password = "Password@123",
            Role = UserRole.Employee
        };
    }

    private static UpdateUserDto CreateUpdateRequest()
    {
        return new UpdateUserDto
        {
            FirstName = "Harini Updated",
            LastName = "Gunasekarapandian",
            Email = "updated@test.com",
            Password = null,
            Role = null
        };
    }
}
