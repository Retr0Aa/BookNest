using BookNest.Data;
using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookNest.Services;

internal sealed class AuthService(AppDbContext dbContext)
{
    public User? Register(string username, string password)
    {
        var normalizedUsername = username.Trim();
        if (normalizedUsername.Length is < 3 or > 40 ||
            string.IsNullOrWhiteSpace(password) ||
            dbContext.Users.Any(user => user.Username == normalizedUsername))
        {
            return null;
        }

        var user = new User
        {
            Username = normalizedUsername,
            PasswordHash = PasswordService.Hash(password)
        };
        dbContext.Users.Add(user);
        try
        {
            dbContext.SaveChanges();
        }
        catch (DbUpdateException)
        {
            dbContext.Entry(user).State = EntityState.Detached;
            throw;
        }

        return user;
    }

    public User? Login(string username, string password)
    {
        var user = dbContext.Users.SingleOrDefault(account => account.Username == username.Trim());
        return user is not null && PasswordService.Verify(password, user.PasswordHash)
            ? user
            : null;
    }
}
