using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.AuthorsPages;

public class DetailsModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public DetailsModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    public Authors Authors { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var author = await _context.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.ID == id);
        if (author is null)
        {
            return NotFound();
        }

        Authors = author;
        return Page();
    }
}
