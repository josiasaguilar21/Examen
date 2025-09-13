using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Models
{
    [Table("BIBLIOTECAS")]
    public class Biblioteca
    {
        public Biblioteca(string nombre, string ubicacion, string telefono, string horarioApertura, string horarioCierre, string email, string encargado, int cantidadLibros)
        {
            this.nombre = nombre;
            this.ubicacion = ubicacion;
            this.telefono = telefono;
            this.horarioApertura = horarioApertura;
            this.horarioCierre = horarioCierre;
            this.email = email;
            this.encargado = encargado;
            this.cantidadLibros = cantidadLibros;
            this.libros = new List<Libro>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("NOMBRE")]
        public string nombre { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("UBICACION")]
        public string ubicacion { get; set; }

        [Required]
        [MaxLength(15)]
        [Column("TELEFONO")]
        public string telefono { get; set; }

        [Required]
        [MaxLength(5)]
        [Column("HORARIO_APERTURA")]
        public string horarioApertura { get; set; }

        [Required]
        [MaxLength(5)]
        [Column("HORARIO_CIERRE")]
        public string horarioCierre { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        [Column("EMAIL")]
        public string email { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("ENCARGADO")]
        public string encargado { get; set; }

        [Required]
        [Column("CANTIDAD_LIBROS")]
        public int cantidadLibros { get; set; }

        [Required]
        [Column("FECHA_CREACION")]
        public DateTime fechaCreacion { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(1)]
        [Column("ESTADO")]
        public string estado { get; set; } = "A";

        public List<Libro> libros { get; set; }

        public void Imprimir()
        {
            Console.WriteLine($"ID: {id}, NOMBRE: {nombre}, UBICACION: {ubicacion}, TELEFONO: {telefono}, HORARIO_APERTURA: {horarioApertura}, HORARIO_CIERRE: {horarioCierre}, EMAIL: {email}, ENCARGADO: {encargado}, CANTIDAD_LIBROS: {cantidadLibros}, FECHA_CREACION: {fechaCreacion}, ESTADO: {estado}");
        }
    }
}
