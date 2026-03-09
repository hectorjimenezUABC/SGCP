using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGCP.Migrations.SgcpDb
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalendariosFIAD",
                columns: table => new
                {
                    IdCalendario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCalendario = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    EstadoCalendario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalendariosFIAD", x => x.IdCalendario);
                });

            migrationBuilder.CreateTable(
                name: "Periodos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCalendario = table.Column<int>(type: "int", nullable: false),
                    CicloPeriodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaInicioPeriodo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalPeriodo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicioClases = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalClases = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialOrdinarios = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalOrdinarios = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialExtraordinarios = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalExtraordinarios = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialEncuadres = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalEncuadres = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialRSA = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalRSA = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialPAAD = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalPAAD = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialIAD = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalIAD = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaInicialEvidencias = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalEvidencias = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstadoPeriodo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Periodos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Periodos_CalendariosFIAD_IdCalendario",
                        column: x => x.IdCalendario,
                        principalTable: "CalendariosFIAD",
                        principalColumn: "IdCalendario");
                });

            migrationBuilder.CreateTable(
                name: "DiasNoHabiles",
                columns: table => new
                {
                    IdDiaNoHabil = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPeriodo = table.Column<int>(type: "int", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiasNoHabiles", x => x.IdDiaNoHabil);
                    table.ForeignKey(
                        name: "FK_DiasNoHabiles_Periodos_IdPeriodo",
                        column: x => x.IdPeriodo,
                        principalTable: "Periodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventosFIAD",
                columns: table => new
                {
                    IdEvento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPeriodo = table.Column<int>(type: "int", nullable: false),
                    NombreEvento = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraInicio = table.Column<TimeOnly>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosFIAD", x => x.IdEvento);
                    table.ForeignKey(
                        name: "FK_EventosFIAD_Periodos_IdPeriodo",
                        column: x => x.IdPeriodo,
                        principalTable: "Periodos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DiasNoHabiles_IdPeriodo",
                table: "DiasNoHabiles",
                column: "IdPeriodo");

            migrationBuilder.CreateIndex(
                name: "IX_EventosFIAD_IdPeriodo",
                table: "EventosFIAD",
                column: "IdPeriodo");

            migrationBuilder.CreateIndex(
                name: "IX_Periodos_IdCalendario",
                table: "Periodos",
                column: "IdCalendario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiasNoHabiles");

            migrationBuilder.DropTable(
                name: "EventosFIAD");

            migrationBuilder.DropTable(
                name: "Periodos");

            migrationBuilder.DropTable(
                name: "CalendariosFIAD");
        }
    }
}
