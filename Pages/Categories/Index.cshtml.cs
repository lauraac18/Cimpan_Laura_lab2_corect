using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cimpan_Laura_lab2.Data;
using Cimpan_Laura_lab2.Models;
using Cimpan_Laura_lab2.Models.ViewModels;

namespace Cimpan_Laura_lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Cimpan_Laura_lab2Context _context;

        public IndexModel(Cimpan_Laura_lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;
        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            Category = CategoryData.Categories.ToList();

            if (id != null)
            {
                CategoryID = id.Value;
                var category = CategoryData.Categories
                    .SingleOrDefault(c => c.ID == id.Value);

                if (category != null)
                {
                    CategoryData.Books = category.BookCategories
                        .Select(bc => bc.Book)
                        .OrderBy(b => b.Title)
                        .ToList();
                }
            }
        }
    }
}
