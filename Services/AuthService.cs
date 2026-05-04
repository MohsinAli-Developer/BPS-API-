using BPS_API.Models;
using BPS_API.Repository;

namespace BPS_API.Services
{
    public class AuthService : IAuthService
    { 
        private readonly IAuthRepository _repo;

        public AuthService(IAuthRepository repo)
        {
            _repo = repo;
        }

        public Task<LoginModel> LoginAsync(string empid, string password, string uniqueid)
        {
            // Business rules go here later
            return _repo.LoginAsync(empid, password,uniqueid);
        }
    }
}
