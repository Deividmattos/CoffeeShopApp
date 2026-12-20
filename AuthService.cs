
using System.Net.Mail;
using System.Security.Cryptography;
using CoffeeShopApp.Data;
using CoffeeShopApp.Models;

namespace CoffeeShopApp.Services;

public class AuthService
{
    private readonly AppDatabase _database;

    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 210000;

    public AuthService(AppDatabase database)
    {
        _database = database;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(
        string fullName,
        string email,
        string password,
        string confirmPassword)
    {
        fullName = fullName.Trim();
        email = email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(fullName))
            return (false, "Please enter your full name.");

        if (!IsValidEmail(email))
            return (false, "Please enter a valid email address.");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return (false, "Password must contain at least 8 characters.");

        if (password != confirmPassword)
            return (false, "Passwords do not match.");

        var existingUser = await _database.GetUserByEmailAsync(email);

        if (existingUser != null)
            return (false, "This email is already registered.");

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        var user = new User
        {
            FullName = fullName,
            Email = email,
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = Convert.ToBase64String(hash)
        };

        await _database.AddUserAsync(user);

        return (true, "Account created successfully!");
    }

    public async Task<(bool Success, string Message)> LoginAsync(
        string email,
        string password)
    {
        email = email.Trim().ToLowerInvariant();

        if (!IsValidEmail(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return (false, "Invalid email or password.");
        }

        var user = await _database.GetUserByEmailAsync(email);

        if (user == null)
            return (false, "Invalid email or password.");

        byte[] salt = Convert.FromBase64String(user.PasswordSalt);
        byte[] storedHash = Convert.FromBase64String(user.PasswordHash);

        byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        bool passwordMatches =
            CryptographicOperations.FixedTimeEquals(
                storedHash,
                enteredHash);

        if (!passwordMatches)
            return (false, "Invalid email or password.");

        return (true, "Login successful!");
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return address.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
