using Microsoft.EntityFrameworkCore;
using Models;

namespace DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        // add-migration AddCategoryTableToDb
        // update-database 
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Fiction", Description = "Novels, adventure, romance" },
                new Category { CategoryId = 2, CategoryName = "Science", Description = "Physics, Chemistry, Biology" },
                new Category { CategoryId = 3, CategoryName = "Business", Description = "Management, Marketing, Finance" }
            );

            modelBuilder.Entity<Book>().HasData(
               new Book
               {
                   BookId = 1,
                   Title = "Fortune of Time",
                   Author = "Billy Spark",
                   ISBN = "SWD9999001",
                   PublishedYear = 2012,
                   CategoryId = 1
               },
               new Book
               {
                   BookId = 2,
                   Title = "Dark Skies",
                   Author = "Nancy Hoover",
                   ISBN = "CAW777777701",
                   PublishedYear = 2015,
                   CategoryId = 1
               },
               new Book
               {
                   BookId = 3,
                   Title = "Vanish in the Sunset",
                   Author = "Julian Button",
                   ISBN = "RITO5555501",
                   PublishedYear = 2015,
                   CategoryId = 1
               },
               new Book
               {
                   BookId = 4,
                   Title = "Cotton Candy",
                   Author = "Abby Muscles",
                   ISBN = "WS3333333301",
                   PublishedYear = 2020,
                   CategoryId = 2
               },
               new Book
               {
                   BookId = 5,
                   Title = "Rock in the Ocean",
                   Author = "Ron Parker",
                   ISBN = "SOTJ1111111101",
                   PublishedYear = 2012,
                   CategoryId = 2
               },
               new Book
               {
                   BookId = 6,
                   Title = "Leaves and Wonders",
                   Author = "Laura Phantom",
                   ISBN = "FOT000000001",
                   PublishedYear = 2014,
                   CategoryId = 3
               }
               );
        }
    }
}
