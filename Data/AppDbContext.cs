using Microsoft.EntityFrameworkCore;

namespace MIDTERM_A4_BSIT32E1_RAQUEM_LORENZO.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Quote> Quotes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "sweet" },
                new Category { Id = 2, Name = "funny" },
                new Category { Id = 3, Name = "dark" },
                new Category { Id = 4, Name = "sarcastic" }
            );
        }
    }
}

    

