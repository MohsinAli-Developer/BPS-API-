using BPS_API.Models;

namespace BPS_API.Repository
{
    public interface IAuthRepository
    {
        Task<LoginModel> LoginAsync(string empid, string password, string uniqueid);

    }
}
