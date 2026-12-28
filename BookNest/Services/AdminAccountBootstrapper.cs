using BookNest.Data;
using BookNest.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BookNest.Services;

internal sealed class AdminAccountBootstrapper(AppDbContext dbContext, IConfiguration configuration)
{
    public bool EnsureConfiguredAdmin()
    {
        var username = configuration["Admin:Username"];
        var password = configuration["Admin:Password"];
        if (string.IsNullOrWhiteSpace(username) && string.IsNullOrWhiteSpace(password))
        {
            return false;
        }

        username = username?.Trim();
        if (string.IsNullOrWhiteSpace(username) ||
            username.Length is < 3 or > 40 ||
            string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException(
                "Configure both Admin:Username (3-40 characters) and Admin:Password in User Secrets or environment variables.");
        }

        var existingUser = dbContext.Users.SingleOrDefault(user => user.Username == username);
        if (existingUser is not null)
        {
            if (!existingUser.IsAdmin)
            {
                throw new InvalidOperationException(
                    "The configured admin username already belongs to a non-admin account. Choose a different Admin:Username.");
            }

            return false;
        }

        dbContext.Users.Add(new User
        {
            Username = username,
            PasswordHash = PasswordService.Hash(password),
            IsAdmin = true
        });
        dbContext.SaveChanges();
        return true;
    }
}
