using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using tes_case.Models;
using tes_case.Repositories;

namespace tes_case.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _repo;
        private readonly IMemoryCache _cache;
        private const string UserListCacheKey = "UserList";

        public UserController(IUserRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _cache.GetOrCreateAsync(UserListCacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60);
                return await _repo.GetAllAsync();
            });
            
            var result = users.Select(u => new { u.Id, u.Name, u.Email, u.PhoneNumber, u.Status, u.CreatedAt, u.UpdatedAt });
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(new { user.Id, user.Name, user.Email, user.PhoneNumber, user.Status, user.CreatedAt, user.UpdatedAt });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var exists = await _repo.GetByEmailAsync(req.Email);
            if (exists != null) return Conflict(new { message = "Email already exists" });

            var user = new User
            {
                Name = req.Name,
                Email = req.Email,
                PhoneNumber = req.PhoneNumber,
                PasswordHash = req.PasswordHash,
                Status = req.Status ?? "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(user);
            _cache.Remove(UserListCacheKey); // Invalidate cache
            return CreatedAtAction(nameof(Get), new { id = user.Id }, new { user.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequest req)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return NotFound();

            user.Name = req.Name ?? user.Name;
            user.PhoneNumber = req.PhoneNumber ?? user.PhoneNumber;
            user.Status = req.Status ?? user.Status;
            user.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(user);
            _cache.Remove(UserListCacheKey); // Invalidate cache
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user == null) return NotFound();

            await _repo.DeleteAsync(user);
            _cache.Remove(UserListCacheKey); // Invalidate cache
            return NoContent();
        }
    }

    public class CreateUserRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // for admin creation; normally you'd pass a password
        public string? PhoneNumber { get; set; }
        public string? Status { get; set; }
    }

    public class UpdateUserRequest
    {
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Status { get; set; }
    }
}
