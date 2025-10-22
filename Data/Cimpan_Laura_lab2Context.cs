using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Cimpan_Laura_lab2.Models;

namespace Cimpan_Laura_lab2.Data
{
    public class Cimpan_Laura_lab2Context : DbContext
    {
        public Cimpan_Laura_lab2Context (DbContextOptions<Cimpan_Laura_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Cimpan_Laura_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Cimpan_Laura_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Cimpan_Laura_lab2.Models.Category> Category { get; set; } = default!;
    }
}
