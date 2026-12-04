using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.AuthorsPages;

public class EditModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public EditModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Authors Authors { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var author = await _context.Authors.FindAsync(id);
        if (author is null)
        {
            return NotFound();
        }

        Authors = author;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var author = await _context.Authors.FindAsync(Authors.ID);
        if (author is null)
        {
            return NotFound();
        }

        author.FirstName = Authors.FirstName;
        author.LastName = Authors.LastName;
        await _context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
