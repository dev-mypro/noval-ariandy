using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using tes_case.Models;

namespace tes_case.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, int count = 5)
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            
            if (db.Users.Any())
            {
                Console.WriteLine("Users already exist. Skipping seed.");
                return;
            }

            var users = new[]
            {
                new User {
                    Id = Guid.NewGuid().ToString(),
                    Email = "user1@example.com",
                    Name = "user1",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password1!"),
                    PhoneNumber = "555-0101",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                },
                new User {
                    Id = Guid.NewGuid().ToString(),
                    Email = "user2@example.com",
                    Name = "user2",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password2!"),
                    PhoneNumber = "555-0102",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                },
                new User {
                    Id = Guid.NewGuid().ToString(),
                    Email = "user3@example.com",
                    Name = "user3",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password3!"),
                    PhoneNumber = "555-0103",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                },
                new User {
                    Id = Guid.NewGuid().ToString(),
                    Email = "user4@example.com",
                    Name = "user4",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password4!"),
                    PhoneNumber = "555-0104",
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                }
            };

            db.Users.AddRange(users.Take(count));
            await db.SaveChangesAsync();
            Console.WriteLine($"Seeded {Math.Min(count, users.Length)} users successfully.");
        }
    }
}
