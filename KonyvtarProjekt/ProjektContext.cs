using KonyvtarProjekt.Classes;
using Microsoft.EntityFrameworkCore;
using System;
using KonyvtarShared;
namespace KonyvtarProjekt
{
    public class ProjektContext : DbContext
    {
        public ProjektContext(DbContextOptions<ProjektContext> options)
    : base(options)
        {
        }

        public DbSet<Books> Books { get; set; }
        public DbSet<Readers> Readers { get; set; } 
        public DbSet<Loan> Loans { get; set; }
    }
}
