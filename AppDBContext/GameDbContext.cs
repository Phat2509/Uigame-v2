using Microsoft.EntityFrameworkCore;
using Uigame.Models;

namespace Uigame.appDBContext
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

        public DbSet<Register> NguoiDung { get; set; }
        public DbSet<Register> Users { get; set; }

        public DbSet<UserCameraSettings> UserCameraSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Register>().ToTable("NguoiDung");
        }
    }
}