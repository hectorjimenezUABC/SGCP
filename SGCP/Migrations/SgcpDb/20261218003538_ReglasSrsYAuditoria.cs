using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGCP.Migrations.SgcpDb
{
    /// <inheritdoc />
    public partial class ReglasSrsYAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiasNoHabiles_Periodos_IdPeriodo",
                table: "DiasNoHabiles");

            migrationBuilder.DropForeignKey(
                name: "FK_EventosFIAD_Periodos_IdPeriodo",
                table: "EventosFIAD");

            migrationBuilder.DropForeignKey(
                name: "FK_Periodos_CalendariosFIAD_IdCalendario",
                table: "Periodos");

            migrationBuilder.AddColumn<int>(
                name: "Anio",
                table: "CalendariosFIAD",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Auditoria",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UsuarioNombre = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Operacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Entidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EntidadId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ValoresAnteriores = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValoresNuevos = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Auditoria", x => x.Id);
                });

            // Normaliza datos existentes antes de crear las restricciones del SRS.
            migrationBuilder.Sql(@"
UPDATE Periodos SET EstadoPeriodo = 'Inactivo' WHERE EstadoPeriodo NOT IN ('Inactivo','Activo','Finalizado');
-- Si hubiera más de un periodo activo, se conserva sólo el más reciente (RF-09).
WITH Activos AS (
    SELECT Id, ROW_NUMBER() OVER (ORDER BY FechaInicioPeriodo DESC, Id DESC) AS n
    FROM Periodos WHERE EstadoPeriodo = 'Activo')
UPDATE Periodos SET EstadoPeriodo = 'Finalizado' WHERE Id IN (SELECT Id FROM Activos WHERE n > 1);
UPDATE CalendariosFIAD SET EstadoCalendario = 'Inactivo' WHERE EstadoCalendario NOT IN ('Activo','Inactivo');
UPDATE EventosFIAD SET CategoriaEvento = N'Académico' WHERE CategoriaEvento NOT IN (N'Académico', N'Administrativo');
");

            migrationBuilder.CreateIndex(
                name: "UX_Periodos_Ciclo",
                table: "Periodos",
                column: "CicloPeriodo",
                unique: true,
                filter: "[CicloPeriodo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Periodos_UnicoActivo",
                table: "Periodos",
                column: "EstadoPeriodo",
                unique: true,
                filter: "[EstadoPeriodo] = 'Activo'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Periodos_Clases",
                table: "Periodos",
                sql: "[FechaFinalClases] >= [FechaInicioClases]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Periodos_Encuadres",
                table: "Periodos",
                sql: "[FechaFinalEncuadres] >= [FechaInicialEncuadres]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Periodos_Estado",
                table: "Periodos",
                sql: "[EstadoPeriodo] IN ('Inactivo','Activo','Finalizado')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Periodos_Extraordinarios",
                table: "Periodos",
                sql: "[FechaFinalExtraordinarios] >= [FechaInicialExtraordinarios]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Periodos_Ordinarios",
                table: "Periodos",
                sql: "[FechaFinalOrdinarios] >= [FechaInicialOrdinarios]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Periodos_Rango",
                table: "Periodos",
                sql: "[FechaFinalPeriodo] > [FechaInicioPeriodo]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EventosFIAD_Fechas",
                table: "EventosFIAD",
                sql: "[FechaFin] >= [FechaInicio]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_EventosFIAD_Horas",
                table: "EventosFIAD",
                sql: "[HoraFin] > [HoraInicio]");

            migrationBuilder.CreateIndex(
                name: "UX_DiasNoHabiles_Periodo_Fecha",
                table: "DiasNoHabiles",
                columns: new[] { "IdPeriodo", "Fecha" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_CalendariosFIAD_Anio",
                table: "CalendariosFIAD",
                column: "Anio",
                unique: true,
                filter: "[Anio] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_CalendariosFIAD_Nombre",
                table: "CalendariosFIAD",
                column: "NombreCalendario",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_CalendariosFIAD_Anio",
                table: "CalendariosFIAD",
                sql: "[Anio] IS NULL OR [Anio] BETWEEN 2000 AND 2100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CalendariosFIAD_Estado",
                table: "CalendariosFIAD",
                sql: "[EstadoCalendario] IN ('Activo','Inactivo')");

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_Entidad",
                table: "Auditoria",
                columns: new[] { "Entidad", "EntidadId" });

            migrationBuilder.CreateIndex(
                name: "IX_Auditoria_Fecha",
                table: "Auditoria",
                column: "FechaUtc");

            migrationBuilder.AddForeignKey(
                name: "FK_DiasNoHabiles_Periodos_IdPeriodo",
                table: "DiasNoHabiles",
                column: "IdPeriodo",
                principalTable: "Periodos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EventosFIAD_Periodos_IdPeriodo",
                table: "EventosFIAD",
                column: "IdPeriodo",
                principalTable: "Periodos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Periodos_CalendariosFIAD_IdCalendario",
                table: "Periodos",
                column: "IdCalendario",
                principalTable: "CalendariosFIAD",
                principalColumn: "IdCalendario",
                onDelete: ReferentialAction.Restrict);

            // RNF-04: la bitácora es inmutable; se rechaza cualquier UPDATE o DELETE.
            migrationBuilder.Sql(@"
CREATE TRIGGER TR_Auditoria_Inmutable ON Auditoria
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    THROW 51000, 'La tabla Auditoria es de sólo inserción: no se permiten UPDATE ni DELETE.', 1;
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Auditoria_Inmutable");

            migrationBuilder.DropForeignKey(
                name: "FK_DiasNoHabiles_Periodos_IdPeriodo",
                table: "DiasNoHabiles");

            migrationBuilder.DropForeignKey(
                name: "FK_EventosFIAD_Periodos_IdPeriodo",
                table: "EventosFIAD");

            migrationBuilder.DropForeignKey(
                name: "FK_Periodos_CalendariosFIAD_IdCalendario",
                table: "Periodos");

            migrationBuilder.DropTable(
                name: "Auditoria");

            migrationBuilder.DropIndex(
                name: "UX_Periodos_Ciclo",
                table: "Periodos");

            migrationBuilder.DropIndex(
                name: "UX_Periodos_UnicoActivo",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Periodos_Clases",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Periodos_Encuadres",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Periodos_Estado",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Periodos_Extraordinarios",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Periodos_Ordinarios",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Periodos_Rango",
                table: "Periodos");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EventosFIAD_Fechas",
                table: "EventosFIAD");

            migrationBuilder.DropCheckConstraint(
                name: "CK_EventosFIAD_Horas",
                table: "EventosFIAD");

            migrationBuilder.DropIndex(
                name: "UX_DiasNoHabiles_Periodo_Fecha",
                table: "DiasNoHabiles");

            migrationBuilder.DropIndex(
                name: "UX_CalendariosFIAD_Anio",
                table: "CalendariosFIAD");

            migrationBuilder.DropIndex(
                name: "UX_CalendariosFIAD_Nombre",
                table: "CalendariosFIAD");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CalendariosFIAD_Anio",
                table: "CalendariosFIAD");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CalendariosFIAD_Estado",
                table: "CalendariosFIAD");

            migrationBuilder.DropColumn(
                name: "Anio",
                table: "CalendariosFIAD");

            migrationBuilder.AddForeignKey(
                name: "FK_DiasNoHabiles_Periodos_IdPeriodo",
                table: "DiasNoHabiles",
                column: "IdPeriodo",
                principalTable: "Periodos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventosFIAD_Periodos_IdPeriodo",
                table: "EventosFIAD",
                column: "IdPeriodo",
                principalTable: "Periodos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Periodos_CalendariosFIAD_IdCalendario",
                table: "Periodos",
                column: "IdCalendario",
                principalTable: "CalendariosFIAD",
                principalColumn: "IdCalendario");
        }
    }
}
