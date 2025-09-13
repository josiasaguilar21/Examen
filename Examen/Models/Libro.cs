using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Models
{
    [Table("LIBROS")]
    public class Libro
    {
        public Libro(string titulo, string autor, string genero, int anioPublicacion, string idioma, string isbn, int paginas, string editorial, int bibliotecaId, DateTime fechaCreacion)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.genero = genero;
            this.anioPublicacion = anioPublicacion;
            this.idioma = idioma;
            this.isbn = isbn;
            this.paginas = paginas;
            this.editorial = editorial;
            this.bibliotecaId = bibliotecaId;
            this.estado = "A";
            this.fechaCreacion = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int id { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("TITULO")]
        public string titulo { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("AUTOR")]
        public string autor { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("GENERO")]
        public string genero { get; set; }

        [Required]
        [Column("ANIO_PUBLICACION")]
        public int anioPublicacion { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("IDIOMA")]
        public string idioma { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("ISBN")]
        public string isbn { get; set; }

        [Required]
        [Column("PAGINAS")]
        public int paginas { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("EDITORIAL")]
        public string editorial { get; set; }

        [Required]
        [Column("BIBLIOTECA_ID")]
        public int bibliotecaId { get; set; } // Relación con la clase Biblioteca

        [ForeignKey("bibliotecaId")]
        public Biblioteca Biblioteca { get; set; }

        [Required]
        [Column("FECHA_CREACION")]
        public DateTime fechaCreacion { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(1)]
        [Column("ESTADO")]
        public string estado { get; set; } = "A";

        public void Imprimir()
        {
            Console.WriteLine($"ID: {id}, TITULO: {titulo}, AUTOR: {autor}, GENERO: {genero}, ANIO_PUBLICACION: {anioPublicacion}, IDIOMA: {idioma}, ISBN: {isbn}, PAGINAS: {paginas}, EDITORIAL: {editorial}, BIBLIOTECA_ID: {bibliotecaId}, FECHA_CREACION: {fechaCreacion}, ESTADO: {estado}");
        }
    }
}