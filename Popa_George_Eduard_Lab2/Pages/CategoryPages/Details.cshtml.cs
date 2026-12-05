using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.CategoryPages;

public class DetailsModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public DetailsModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    public Category Category { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var category = await _context.Category.FirstOrDefaultAsync(item => item.ID == id);
        if (category is null)
        {
            return NotFound();
        }

        Category = category;
        return Page();
    }
}
