using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.BookPages;

public class CreateModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public CreateModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        await LoadSelectListsAsync();
        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(Book.PublisherID, Book.AuthorsID);
            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }

    private async Task LoadSelectListsAsync(int? selectedPublisherID = null, int? selectedAuthorsID = null)
    {
        ViewData["PublisherID"] = new SelectList(
            await _context.Publisher.OrderBy(publisher => publisher.PublisherName).ToListAsync(),
            "ID",
            "PublisherName",
            selectedPublisherID);
        ViewData["AuthorsID"] = new SelectList(
            await _context.Authors
                .OrderBy(author => author.LastName)
                .ThenBy(author => author.FirstName)
                .Select(author => new { author.ID, FullName = author.FirstName + " " + author.LastName })
                .ToListAsync(),
            "ID",
            "FullName",
            selectedAuthorsID);
    }
}
