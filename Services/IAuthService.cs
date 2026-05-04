using BPS_API.Models;

namespace BPS_API.Services
{
    public interface IAuthService
    {
        Task<LoginModel> LoginAsync(string empid, string password, string uniqueid);

    }
}
