using Microsoft.EntityFrameworkCore;
using KYCAPI.Models;

namespace KYCAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Record> Records { get; set; }
    }
}
