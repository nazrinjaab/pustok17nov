using Microsoft.EntityFrameworkCore;
using MVS.Lab.Models;
using MVS.Lab.Models.Base;

namespace MVS.Lab.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option)
        {

        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BookImage> BookImages { get; set; }
        public DbSet<Slide> Slides { get; set; }

    }
}
