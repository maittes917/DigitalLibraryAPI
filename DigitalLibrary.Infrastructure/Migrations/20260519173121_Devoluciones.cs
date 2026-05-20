using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalLibrary.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Devoluciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activa",
                table: "Reservas");

            migrationBuilder.DropColumn(
                name: "Devuelto",
                table: "Prestamos");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaDevuelto",
                table: "Prestamos",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaDevuelto",
                table: "Prestamos");

            migrationBuilder.AddColumn<bool>(
                name: "Activa",
                table: "Reservas",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Devuelto",
                table: "Prestamos",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }
    }
}
