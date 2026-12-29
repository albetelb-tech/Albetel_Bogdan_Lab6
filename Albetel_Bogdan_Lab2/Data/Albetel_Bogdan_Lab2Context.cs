using Albetel_Bogdan_Lab2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Albetel_Bogdan_Lab2.Data;

public class Albetel_Bogdan_Lab2Context(DbContextOptions<Albetel_Bogdan_Lab2Context> options) : IdentityDbContext(options)
{
    public DbSet<Book> Book => Set<Book>();
    public DbSet<Publisher> Publisher => Set<Publisher>();
    public DbSet<Author> Author => Set<Author>();
    public DbSet<Category> Category => Set<Category>();
    public DbSet<BookCategory> BookCategory => Set<BookCategory>();
    public DbSet<Member> Member => Set<Member>();
    public DbSet<Borrowing> Borrowing => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<BookCategory>()
            .HasIndex(link => new { link.BookID, link.CategoryID })
            .IsUnique();
    }
}
