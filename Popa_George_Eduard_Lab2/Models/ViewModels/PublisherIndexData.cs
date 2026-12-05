using Popa_George_Eduard_Lab2.Models;

namespace Popa_George_Eduard_Lab2.ViewModels;

public class PublisherIndexData
{
    public IEnumerable<Publisher> Publishers { get; set; } = new List<Publisher>();
    public IEnumerable<Book>? Books { get; set; }
}
