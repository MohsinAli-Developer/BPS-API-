using BPS_API.Models;
using Microsoft.EntityFrameworkCore;

namespace BPS_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        //public DbSet<BILL_CAT> Employees { get; set; }
        public DbSet<LoginModel> LoginModel { get; set; }

    }
}
