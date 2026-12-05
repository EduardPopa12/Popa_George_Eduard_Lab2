using Microsoft.EntityFrameworkCore;

public class Popa_George_Eduard_Lab2Context(DbContextOptions<Popa_George_Eduard_Lab2Context> options) : DbContext(options)
{
    public DbSet<Popa_George_Eduard_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Popa_George_Eduard_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Popa_George_Eduard_Lab2.Models.Authors> Authors { get; set; } = default!;
    public DbSet<Popa_George_Eduard_Lab2.Models.Category> Category { get; set; } = default!;
    public DbSet<Popa_George_Eduard_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;
}
