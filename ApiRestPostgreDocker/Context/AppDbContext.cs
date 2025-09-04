using ApiRestPostgreDocker.Model;
using Microsoft.EntityFrameworkCore;

namespace ApiRestPostgreDocker.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        public DbSet<MarcasAutos> MarcasAutos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MarcasAutos>().ToTable("MarcasAutos");
            
            modelBuilder.Entity<MarcasAutos>()
                .HasKey(x => x.Id);
            
            modelBuilder.Entity<MarcasAutos>()
                .Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            // DATA SEED 
            modelBuilder.Entity<MarcasAutos>().HasData(
                new MarcasAutos { Id = -1, Nombre = "Toyota" },
                new MarcasAutos { Id = -2, Nombre = "Ford" },
                new MarcasAutos { Id = -3, Nombre = "Chevrolet" }
            );
        }
    }
}
