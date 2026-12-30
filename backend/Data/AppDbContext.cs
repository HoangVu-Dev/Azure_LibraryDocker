using Azure_LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace Azure_LibraryManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            // Category (1) - (n) Book
            entity.HasOne(b => b.Category)
                  .WithMany(c => c.Books)
                  .HasForeignKey(b => b.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Ràng buộc ở mức database
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Books_Price", "[Price] > 0");
                t.HasCheckConstraint("CK_Books_Quantity", "[Quantity] >= 0");
            });
        });

        // Tên thể loại không trùng
        modelBuilder.Entity<Category>()
            .HasIndex(c => c.Name)
            .IsUnique();
    }
}