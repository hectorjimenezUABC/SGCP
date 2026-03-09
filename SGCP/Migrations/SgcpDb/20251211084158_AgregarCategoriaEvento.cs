using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGCP.Migrations.SgcpDb
{
    /// <inheritdoc />
    public partial class AgregarCategoriaEvento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoriaEvento",
                table: "EventosFIAD",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoriaEvento",
                table: "EventosFIAD");
        }
    }
}
