using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.BookPages;

public class CreateModel : BookCategoriesPageModel
{
    private readonly Popa_George_Eduard_Lab2Context _context;

    public CreateModel(Popa_George_Eduard_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        Book = new Book
        {
            BookCategories = new List<BookCategory>()
        };
        PopulateAssignedCategoryData(_context, Book);
        await LoadSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
    {
        if (!ModelState.IsValid)
        {
            Book.BookCategories = selectedCategories?
                .Select(category => new BookCategory { CategoryID = int.Parse(category) })
                .ToList() ?? new List<BookCategory>();
            PopulateAssignedCategoryData(_context, Book);
            await LoadSelectListsAsync(Book.PublisherID, Book.AuthorsID);
            return Page();
        }

        Book.BookCategories = selectedCategories?
            .Select(category => new BookCategory { CategoryID = int.Parse(category) })
            .ToList() ?? new List<BookCategory>();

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
