using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public IndexModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;
    public BookData BookD { get; set; } = new();
    public int BookID { get; set; }
    public int CategoryID { get; set; }

    public async Task OnGetAsync(int? id, int? categoryID)
    {
        BookD = new BookData();
        BookD.Books = await _context.Book
            .Include(book => book.Authors)
            .Include(book => book.Publisher)
            .Include(book => book.BookCategories)
                .ThenInclude(bookCategory => bookCategory.Category)
            .AsNoTracking()
            .OrderBy(book => book.Title)
            .ToListAsync();
        Book = BookD.Books.ToList();

        if (id != null)
        {
            BookID = id.Value;
            var book = BookD.Books
                .Where(item => item.ID == id.Value)
                .Single();
            BookD.Categories = book.BookCategories!
                .Select(bookCategory => bookCategory.Category);
        }

        if (categoryID != null)
        {
            CategoryID = categoryID.Value;
        }
    }
}