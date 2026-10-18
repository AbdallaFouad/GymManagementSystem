using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Reflection.Emit;
namespace GymManagementSystem.DbContexts
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymManagementSystem;Trusted_Connection=True;TrustServerCertificate=true;");
        }
        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new Configurations.PlanConfiguration());
        }
    }
}
