using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kursova4.Models;
using Microsoft.EntityFrameworkCore;


namespace Kursova4.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Budget> Budgets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=KursovaDb;User Id=sa;Password=JD4dfg#!gfdng54!3hgd;TrustServerCertificate=True;");
        }
    }
}
