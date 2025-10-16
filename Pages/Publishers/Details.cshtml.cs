using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cimpan_Laura_lab2.Data;
using Cimpan_Laura_lab2.Models;

namespace Cimpan_Laura_lab2.Pages.Publishers
{
    public class DetailsModel : PageModel
    {
        private readonly Cimpan_Laura_lab2.Data.Cimpan_Laura_lab2Context _context;

        public DetailsModel(Cimpan_Laura_lab2.Data.Cimpan_Laura_lab2Context context)
        {
            _context = context;
        }

        public Publisher Publisher { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var publisher = await _context.Publisher.FirstOrDefaultAsync(m => m.ID == id);
            if (publisher == null)
            {
                return NotFound();
            }
            else
            {
                Publisher = publisher;
            }
            return Page();
        }
    }
}
