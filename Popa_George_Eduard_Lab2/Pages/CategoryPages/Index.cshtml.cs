using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public IndexModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;
    public BookData BookD { get; set; } = new();
    public int CategoryID { get; set; }

    public async Task OnGetAsync(int? id)
    {
        BookD.Categories = await _context.Category
            .Include(category => category.BookCategories!)
                .ThenInclude(bookCategory => bookCategory.Book)
                    .ThenInclude(book => book.Authors)
            .ToListAsync();
        Category = BookD.Categories.ToList();

        if (id != null)
        {
            CategoryID = id.Value;
            Category category = BookD.Categories
                .Where(category => category.ID == id.Value)
                .Single();
            BookD.Books = category.BookCategories!
                .Select(bookCategory => bookCategory.Book);
        }
    }
}
