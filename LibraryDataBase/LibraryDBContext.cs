using Microsoft.EntityFrameworkCore;
using OnlineLibraryDB.Entities;

namespace OnlineLibraryDB.LibraryDataBase
{
    public class LibraryDBContext: DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=AUCE;Initial Catalog=LibraryDBContext;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
            base.OnConfiguring(optionsBuilder);
        }

        public DbSet<Theme> Themes { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Press> Presses { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Lib> Libs { get; set; }
        public DbSet<T_Card> T_Cards { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<S_Card> S_Cards { get; set; }

    }
}
