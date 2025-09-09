using Library.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Pages
{
    public class IndexModel : PageModel
    {
        public List<Book> Books { get; private set; }

        public void OnGet()
        {
            Books = BookRepository.Books.OrderBy(b => b.Title).ToList();
        }
    }
}


