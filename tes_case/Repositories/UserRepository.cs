using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using tes_case.Data;
using tes_case.Models;

namespace tes_case.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        private readonly IMemoryCache _cache;
        private const string AllUsersCacheKey = "all_users";

        public UserRepository(AppDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task AddAsync(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
            _cache.Remove(AllUsersCacheKey);
        }

        public async Task DeleteAsync(User user)
        {
            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            _cache.Remove(AllUsersCacheKey);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            if (!_cache.TryGetValue(AllUsersCacheKey, out IEnumerable<User> users))
            {
                users = await _db.Users.AsNoTracking().ToListAsync();
                _cache.Set(AllUsersCacheKey, users, TimeSpan.FromMinutes(5));
            }
            return users;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _db.Users.FindAsync(id);
        }

        public async Task UpdateAsync(User user)
        {
            _db.Users.Update(user);
            await _db.SaveChangesAsync();
            _cache.Remove(AllUsersCacheKey);
        }
    }
}
