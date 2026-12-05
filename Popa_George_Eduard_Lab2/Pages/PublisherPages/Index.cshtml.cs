using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;
using Popa_George_Eduard_Lab2.ViewModels;

namespace Popa_George_Eduard_Lab2.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public IndexModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    public IList<Publisher> Publisher { get; set; } = default!;
    public PublisherIndexData PublisherData { get; set; } = new();
    public int PublisherID { get; set; }
    public int BookID { get; set; }

    public async Task OnGetAsync(int? id, int? bookID)
    {
        PublisherData = new PublisherIndexData();
        PublisherData.Publishers = await _context.Publisher
            .Include(publisher => publisher.Books!)
                .ThenInclude(book => book.Authors)
            .OrderBy(publisher => publisher.PublisherName)
            .ToListAsync();
        if (id != null)
        {
            PublisherID = id.Value;
            Publisher publisher = PublisherData.Publishers
            .Where(i => i.ID == id.Value).Single();
            PublisherData.Books = publisher.Books;
        }
    }
}
