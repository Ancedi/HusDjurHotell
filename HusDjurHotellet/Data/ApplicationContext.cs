using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HusDjurHotellet.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Owner> Owners => Set<Owner>();
        public DbSet<Pet> Pets => Set<Pet>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "hotel.db");
            optionsBuilder.UseSqlite($"Filename={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Owner>(o =>
            {
                o.HasKey(x => x.Id);

                o.Property(x => x.Id);
                o.Property(x => x.Name).IsRequired();

                o.HasIndex(x => x.Id);

                o.HasMany(x => x.Pets).WithOne(x => x.Owner).OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Pet>(p =>
            {
                p.HasKey(x => x.Id);

                p.Property(x => x.Id);
                p.Property(x => x.Name).IsRequired().HasMaxLength(30);
                p.Property(x => x.Type).IsRequired().HasMaxLength(50);
                p.Property(x => x.CheckInDate).IsRequired();
                p.Property(x => x.IsCheckedOut).IsRequired();

                p.HasOne(x => x.Owner).WithMany(x => x.Pets).HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
