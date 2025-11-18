using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BancoDePreguntas.Migrations
{
    /// <inheritdoc />
    public partial class ProbandoPregunta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ListaPreguntas",
                columns: table => new
                {
                    PreguntaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Texto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RespuestaCorrecta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Asignatura = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unidad = table.Column<int>(type: "int", nullable: true),
                    SubUnidad = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaPreguntas", x => x.PreguntaId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListaPreguntas");
        }
    }
}
