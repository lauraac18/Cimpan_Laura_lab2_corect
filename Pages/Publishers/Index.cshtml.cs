using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cimpan_Laura_lab2.Data;
using Cimpan_Laura_lab2.Models;              
using Cimpan_Laura_lab2.Models.ViewModels;   

namespace Cimpan_Laura_lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Cimpan_Laura_lab2Context _context;

        public IndexModel(Cimpan_Laura_lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = default!;
        public PublisherIndexData PublisherData { get; set; }
        public int PublisherID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            PublisherData = new PublisherIndexData();

            PublisherData.Publishers = await _context.Publisher
                .Include(i => i.Books)
                    .ThenInclude(b => b.Author)
                .OrderBy(i => i.PublisherName)
                .AsNoTracking()
                .ToListAsync();

            if (id != null)
            {
                PublisherID = id.Value;

                var publisher = PublisherData.Publishers
                    .SingleOrDefault(i => i.ID == id.Value);

                if (publisher != null)
                {
                    PublisherData.Books = publisher.Books
                        .OrderBy(b => b.Title)
                        .ToList();
                }
            }
        }
    }
}
