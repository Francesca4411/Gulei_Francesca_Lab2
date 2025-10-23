using Gulei_Francesca_Lab2.Data;
using Gulei_Francesca_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gulei_Francesca_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Gulei_Francesca_Lab2.Data.Gulei_Francesca_Lab2Context _context;

        public IndexModel(Gulei_Francesca_Lab2.Data.Gulei_Francesca_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;
        public BookData BookD { get; set; }
        public int BookID { get; set; }
        public int CategoryID { get; set; }
        public SelectList AuthorsSL { get; set; }
        [BindProperty(SupportsGet = true)]
        public int? SelectedAuthorId { get; set; }

        public async Task OnGetAsync(int? id, int? categoryID)
        {
            BookD = new BookData();

            BookD.Books = await _context.Book
                  .Include(b => b.Publisher)
                  .Include(b => b.Author)
                  .Include(b => b.BookCategories)
                  .ThenInclude(b => b.Category)
                  .AsNoTracking()
                  .OrderBy(b => b.Title)
                  .ToListAsync();

            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books
                    .Where(i => i.ID == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }

        }

        //public async Task OnGetAsync()
        //{
        //    var authors = await _context.Author
        //        .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
        //        .ToListAsync();

        //    AuthorsSL = new SelectList(authors, "ID", "FullName", SelectedAuthorId);

        //    var query = _context.Book.Include(b => b.Author).Include(b => b.Publisher).AsQueryable();

        //    if (SelectedAuthorId.HasValue)
        //    {
        //        query = query.Where(b => b.AuthorID == SelectedAuthorId.Value);
        //    }

        //    Book = await query.ToListAsync();
        //    //Book = await _context.Book.Include(b => b.Publisher).ToListAsync();

        //    //var authorsList = await _context.Author
        //    //.OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
        //    //.ToListAsync();

        //    //AuthorsSL = new SelectList(authors, "ID", "FullName");
        //}
    }
}
