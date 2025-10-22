
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Gulei_Francesca_Lab2.Data;
using Gulei_Francesca_Lab2.Models;

namespace Gulei_Francesca_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Gulei_Francesca_Lab2Context _context;

        public CreateModel(Gulei_Francesca_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "FullName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // repopulează dropdown-urile când există erori de validare
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName", Book?.PublisherID);
                ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "FullName", Book?.AuthorID);
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
