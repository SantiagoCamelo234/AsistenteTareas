using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AsistenteTareas.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ContarRegistros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeroLimite = table.Column<int>(type: "INTEGER", nullable: false),
                    Secuencia = table.Column<string>(type: "TEXT", nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContarRegistros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EdadRegistros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AñoNacimiento = table.Column<int>(type: "INTEGER", nullable: false),
                    Edad = table.Column<int>(type: "INTEGER", nullable: false),
                    EsMayorDeEdad = table.Column<bool>(type: "INTEGER", nullable: false),
                    FechaConsulta = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EdadRegistros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JuegoAdivinar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeroSecreto = table.Column<int>(type: "INTEGER", nullable: false),
                    Intentos = table.Column<int>(type: "INTEGER", nullable: false),
                    Ganado = table.Column<bool>(type: "INTEGER", nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JuegoAdivinar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContarRegistros");

            migrationBuilder.DropTable(
                name: "EdadRegistros");

            migrationBuilder.DropTable(
                name: "JuegoAdivinar");
        }
    }
}
