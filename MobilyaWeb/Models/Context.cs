using Microsoft.EntityFrameworkCore;

namespace MobilyaWeb.Models
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                "Server=localhost;Port=3306;Database=mobilya;User=root;Pwd=;",
                new MySqlServerVersion(new Version(8, 0, 0))
            );
        }

        public DbSet<Urunler> Urunler { get; set; }
        public DbSet<Kategoriler> Kategoriler { get; set; }
        public DbSet<Kullanici> Kullanıcılar { get; set; }
    }
}