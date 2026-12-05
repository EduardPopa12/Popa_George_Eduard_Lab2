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
    public string TitleSort { get; set; } = string.Empty;
    public string AuthorSort { get; set; } = string.Empty;
    public string? CurrentFilter { get; set; }

    public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
    {
        BookD = new BookData();
        TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        AuthorSort = sortOrder == "author" ? "author_desc" : "author";
        CurrentFilter = searchString;

        BookD.Books = await _context.Book
            .Include(book => book.Authors)
            .Include(book => book.Publisher)
            .Include(book => book.BookCategories)
                .ThenInclude(bookCategory => bookCategory.Category)
            .AsNoTracking()
            .OrderBy(book => book.Title)
            .ToListAsync();

        if (!string.IsNullOrEmpty(searchString))
        {
            BookD.Books = BookD.Books.Where(book =>
                book.Authors!.FirstName.Contains(searchString)
                || book.Authors.LastName.Contains(searchString)
                || book.Title.Contains(searchString));
        }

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

        switch (sortOrder)
        {
            case "title_desc":
                BookD.Books = BookD.Books.OrderByDescending(book => book.Title);
                break;
            case "author_desc":
                BookD.Books = BookD.Books.OrderByDescending(book => book.Authors!.FullName);
                break;
            case "author":
                BookD.Books = BookD.Books.OrderBy(book => book.Authors!.FullName);
                break;
            default:
                BookD.Books = BookD.Books.OrderBy(book => book.Title);
                break;
        }

        Book = BookD.Books.ToList();
    }
}