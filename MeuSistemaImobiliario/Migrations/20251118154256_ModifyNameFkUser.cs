using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeuSistemaImobiliario.Migrations
{
    /// <inheritdoc />
    public partial class ModifyNameFkUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbPessoas_tbUsuarios_usuariosUsuarioID",
                table: "tbPessoas");

            migrationBuilder.DropIndex(
                name: "IX_tbPessoas_usuariosUsuarioID",
                table: "tbPessoas");

            migrationBuilder.DropColumn(
                name: "usuariosUsuarioID",
                table: "tbPessoas");

            migrationBuilder.CreateIndex(
                name: "IX_tbPessoas_UsuarioID",
                table: "tbPessoas",
                column: "UsuarioID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbPessoas_tbUsuarios_UsuarioID",
                table: "tbPessoas",
                column: "UsuarioID",
                principalTable: "tbUsuarios",
                principalColumn: "UsuarioID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbPessoas_tbUsuarios_UsuarioID",
                table: "tbPessoas");

            migrationBuilder.DropIndex(
                name: "IX_tbPessoas_UsuarioID",
                table: "tbPessoas");

            migrationBuilder.AddColumn<int>(
                name: "usuariosUsuarioID",
                table: "tbPessoas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tbPessoas_usuariosUsuarioID",
                table: "tbPessoas",
                column: "usuariosUsuarioID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbPessoas_tbUsuarios_usuariosUsuarioID",
                table: "tbPessoas",
                column: "usuariosUsuarioID",
                principalTable: "tbUsuarios",
                principalColumn: "UsuarioID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
