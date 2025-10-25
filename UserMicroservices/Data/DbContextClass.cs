using Microsoft.EntityFrameworkCore;
using UserMicroservices.Model;
namespace UserMicroservices.Data
{
    public class DbContextClass:DbContext
    {
       private readonly IConfiguration _configuration;
        public DbContextClass(IConfiguration configuration)
        {
            _configuration = configuration;          
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("DefaultConnection"), options => options.EnableRetryOnFailure());
        }

        public DbSet<User> Users { get; set; }
    }
}
