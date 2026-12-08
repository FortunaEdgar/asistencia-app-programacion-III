using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AsistenciaApp.Migrations
{
    /// <inheritdoc />
    public partial class RelacionEmpleadoAsistencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Asistencias_CodigoEmpleado_Fecha",
                table: "Asistencias");

            migrationBuilder.DropColumn(
                name: "CodigoEmpleado",
                table: "Asistencias");

            migrationBuilder.DropColumn(
                name: "NombreEmpleado",
                table: "Asistencias");

            migrationBuilder.AddColumn<Guid>(
                name: "EmpleadoId",
                table: "Asistencias",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Empleados",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Apellido = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Cargo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Asistencias",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2b7a-3d4e-4f5a-9b6c-1a2b3c4d5e01"),
                column: "EmpleadoId",
                value: new Guid("3b9d6c1e-7a2f-4e8b-9c5d-2f1a0e4b6c01"));

            migrationBuilder.UpdateData(
                table: "Asistencias",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2b7a-3d4e-4f5a-9b6c-1a2b3c4d5e02"),
                column: "EmpleadoId",
                value: new Guid("3b9d6c1e-7a2f-4e8b-9c5d-2f1a0e4b6c02"));

            migrationBuilder.InsertData(
                table: "Empleados",
                columns: new[] { "Id", "Apellido", "Cargo", "Codigo", "Nombre" },
                values: new object[,]
                {
                    { new Guid("3b9d6c1e-7a2f-4e8b-9c5d-2f1a0e4b6c01"), "Martinez", "Analista de Recursos Humanos", "EMP-001", "Ana" },
                    { new Guid("3b9d6c1e-7a2f-4e8b-9c5d-2f1a0e4b6c02"), "Perez", "Tecnico de Soporte", "EMP-002", "Luis" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asistencias_EmpleadoId_Fecha",
                table: "Asistencias",
                columns: new[] { "EmpleadoId", "Fecha" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_Codigo",
                table: "Empleados",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Asistencias_Empleados_EmpleadoId",
                table: "Asistencias",
                column: "EmpleadoId",
                principalTable: "Empleados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Asistencias_Empleados_EmpleadoId",
                table: "Asistencias");

            migrationBuilder.DropTable(
                name: "Empleados");

            migrationBuilder.DropIndex(
                name: "IX_Asistencias_EmpleadoId_Fecha",
                table: "Asistencias");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "Asistencias");

            migrationBuilder.AddColumn<string>(
                name: "CodigoEmpleado",
                table: "Asistencias",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NombreEmpleado",
                table: "Asistencias",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Asistencias",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2b7a-3d4e-4f5a-9b6c-1a2b3c4d5e01"),
                columns: new[] { "CodigoEmpleado", "NombreEmpleado" },
                values: new object[] { "EMP-001", "Ana Martinez" });

            migrationBuilder.UpdateData(
                table: "Asistencias",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2b7a-3d4e-4f5a-9b6c-1a2b3c4d5e02"),
                columns: new[] { "CodigoEmpleado", "NombreEmpleado" },
                values: new object[] { "EMP-002", "Luis Perez" });

            migrationBuilder.CreateIndex(
                name: "IX_Asistencias_CodigoEmpleado_Fecha",
                table: "Asistencias",
                columns: new[] { "CodigoEmpleado", "Fecha" },
                unique: true);
        }
    }
}
