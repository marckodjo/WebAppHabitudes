using Microsoft.EntityFrameworkCore;
using WebAppHabitudes.Models;

namespace WebAppHabitudes.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Habitude> Habitudes { get; set; }
    }
}