using Microsoft.EntityFrameworkCore;
using GymManagement.Models;
using System.Reflection;
namespace GymManagement.DbContexts
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext>  options) : base(options) { }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
            
        //    optionsBuilder.UseSqlServer("Server=.; Database=GymDb; Trusted_Connection=True; TrustServerCertificate=True;");
        //}
        public DbSet<Plan> Plans { get; set; }
    }
}
