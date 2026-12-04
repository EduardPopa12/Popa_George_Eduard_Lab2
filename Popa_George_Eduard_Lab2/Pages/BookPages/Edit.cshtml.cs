using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.BookPages;

public class EditModel : PageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public EditModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == id);
        if (book is null)
        {
            return NotFound();
        }
        Book = book;
        await LoadSelectListsAsync(Book.PublisherID, Book.AuthorsID);
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync(Book.PublisherID, Book.AuthorsID);
            return Page();
        }

        _context.Attach(Book).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BookExists(Book.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool BookExists(int id)
    {
        return _context.Book.Any(e => e.ID == id);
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
