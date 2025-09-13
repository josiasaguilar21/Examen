using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examen.Migrations
{
    /// <inheritdoc />
    public partial class Exam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BIBLIOTECAS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UBICACION = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TELEFONO = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    HORARIO_APERTURA = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    HORARIO_CIERRE = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    EMAIL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ENCARGADO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CANTIDAD_LIBROS = table.Column<int>(type: "int", nullable: false),
                    FECHA_CREACION = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ESTADO = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BIBLIOTECAS", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LIBROS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TITULO = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AUTOR = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GENERO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ANIO_PUBLICACION = table.Column<int>(type: "int", nullable: false),
                    IDIOMA = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PAGINAS = table.Column<int>(type: "int", nullable: false),
                    EDITORIAL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BIBLIOTECA_ID = table.Column<int>(type: "int", nullable: false),
                    FECHA_CREACION = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ESTADO = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LIBROS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LIBROS_BIBLIOTECAS_BIBLIOTECA_ID",
                        column: x => x.BIBLIOTECA_ID,
                        principalTable: "BIBLIOTECAS",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LIBROS_BIBLIOTECA_ID",
                table: "LIBROS",
                column: "BIBLIOTECA_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LIBROS");

            migrationBuilder.DropTable(
                name: "BIBLIOTECAS");
        }
    }
}
