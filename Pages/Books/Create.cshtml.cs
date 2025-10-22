using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Cimpan_Laura_lab2.Data;
using Cimpan_Laura_lab2.Models;

namespace Cimpan_Laura_lab2.Pages.Books
{
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Cimpan_Laura_lab2.Data.Cimpan_Laura_lab2Context _context;

        public CreateModel(Cimpan_Laura_lab2.Data.Cimpan_Laura_lab2Context context)
        {
            _context = context;
        }
        [BindProperty]
        public Book Book { get; set; }
        [BindProperty]
        public string[] selectedCategories { get; set; }

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "FullName");

            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);

            return Page();
        }



        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {

            if (!ModelState.IsValid)
            {
                PopulateAssignedCategoryData(_context, Book);
                return Page();
            }

            if (selectedCategories != null)
            {
                Book.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    Book.BookCategories.Add(new BookCategory { CategoryID = int.Parse(cat) });
                }
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
