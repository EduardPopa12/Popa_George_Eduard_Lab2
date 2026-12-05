using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.Pages.BookPages;

public class EditModel : BookCategoriesPageModel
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

        Book = await _context.Book
            .Include(book => book.Publisher)
            .Include(book => book.Authors)
            .Include(book => book.BookCategories)
                .ThenInclude(bookCategory => bookCategory.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(book => book.ID == id);
        if (Book is null)
        {
            return NotFound();
        }

        PopulateAssignedCategoryData(_context, Book);
        await LoadSelectListsAsync(Book.PublisherID, Book.AuthorsID);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
    {
        if (id is null)
        {
            return NotFound();
        }

        var bookToUpdate = await _context.Book
            .Include(book => book.Publisher)
            .Include(book => book.Authors)
            .Include(book => book.BookCategories)
                .ThenInclude(bookCategory => bookCategory.Category)
            .FirstOrDefaultAsync(book => book.ID == id);
        if (bookToUpdate is null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync<Book>(
            bookToUpdate,
            "Book",
            book => book.Title,
            book => book.AuthorsID,
            book => book.Price,
            book => book.PublishingDate,
            book => book.PublisherID))
        {
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        UpdateBookCategories(_context, selectedCategories, bookToUpdate);
        Book = bookToUpdate;
        PopulateAssignedCategoryData(_context, bookToUpdate);
        await LoadSelectListsAsync(Book.PublisherID, Book.AuthorsID);
        return Page();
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
