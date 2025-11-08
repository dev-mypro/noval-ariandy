using System.Threading.Tasks;
using tes_case.Models;

namespace tes_case.Services
{
    public interface IAuthService
    {
        Task<(bool Success, string? Error)> RegisterAsync(string name, string email, string password, string? phone);
        Task<(bool Success, string? Token, string? Error)> AuthenticateAsync(string email, string password);
    }
}
