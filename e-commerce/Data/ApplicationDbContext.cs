using Microsoft.EntityFrameworkCore;
using Cinema.Models;

namespace Cinema.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Cinemas> Cinemas { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Actors> Actors { get; set; }
        public DbSet<Movie> Movie { get; set; }
        public DbSet<MovieImage> MovieImages { get; set; }

        public DbSet<MovieSchedule> MovieSchedules { get; set; }
        public DbSet<MovieActors> MovieActors { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Cinema;Integrated Security=True;TrustServerCertificate=True;");
        //}
    }
}
