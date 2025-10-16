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
    public class IndexModel : PageModel
    {
        private readonly Cimpan_Laura_lab2.Data.Cimpan_Laura_lab2Context _context;

        public IndexModel(Cimpan_Laura_lab2.Data.Cimpan_Laura_lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Publisher = await _context.Publisher.ToListAsync();
        }
    }
}
