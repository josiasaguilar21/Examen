using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Context
{
    public class General_Context : DbContext
    {
        public DbSet<Models.Biblioteca> Bibliotecas => Set<Models.Biblioteca>();
        public DbSet<Models.Libro> libros => Set<Models.Libro>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Examen;User Id=sa;Password=Password123;TrustServerCertificate=True;");
        }











        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //  optionsBuilder.UseSqlServer("Server=PC16_LAB1\\SQLEXPRESS;Database=Leccion;User Id=sa;Password=tu_contraseña;TrustServerCertificate=True;");
        //}


    }
}
