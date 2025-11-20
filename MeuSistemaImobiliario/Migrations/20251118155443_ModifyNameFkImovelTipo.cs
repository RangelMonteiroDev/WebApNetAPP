using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeuSistemaImobiliario.Migrations
{
    /// <inheritdoc />
    public partial class ModifyNameFkImovelTipo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbImovel_tbPessoas_pessoasPessoaID",
                table: "tbImovel");

            migrationBuilder.DropForeignKey(
                name: "FK_tbImovel_tbTipoImovel_TipoImovelImovelTipoID",
                table: "tbImovel");

            migrationBuilder.DropForeignKey(
                name: "FK_tbImovel_tbUsuarios_usuariosUsuarioID",
                table: "tbImovel");

            migrationBuilder.DropIndex(
                name: "IX_tbImovel_pessoasPessoaID",
                table: "tbImovel");

            migrationBuilder.DropIndex(
                name: "IX_tbImovel_TipoImovelImovelTipoID",
                table: "tbImovel");

            migrationBuilder.DropIndex(
                name: "IX_tbImovel_usuariosUsuarioID",
                table: "tbImovel");

            migrationBuilder.DropColumn(
                name: "TipoImovelImovelTipoID",
                table: "tbImovel");

            migrationBuilder.DropColumn(
                name: "pessoasPessoaID",
                table: "tbImovel");

            migrationBuilder.DropColumn(
                name: "usuariosUsuarioID",
                table: "tbImovel");

            migrationBuilder.CreateIndex(
                name: "IX_tbImovel_ImovelTipoID",
                table: "tbImovel",
                column: "ImovelTipoID");

            migrationBuilder.CreateIndex(
                name: "IX_tbImovel_PessoaID",
                table: "tbImovel",
                column: "PessoaID");

            migrationBuilder.CreateIndex(
                name: "IX_tbImovel_UsuarioID",
                table: "tbImovel",
                column: "UsuarioID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbImovel_tbPessoas_PessoaID",
                table: "tbImovel",
                column: "PessoaID",
                principalTable: "tbPessoas",
                principalColumn: "PessoaID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbImovel_tbTipoImovel_ImovelTipoID",
                table: "tbImovel",
                column: "ImovelTipoID",
                principalTable: "tbTipoImovel",
                principalColumn: "ImovelTipoID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbImovel_tbUsuarios_UsuarioID",
                table: "tbImovel",
                column: "UsuarioID",
                principalTable: "tbUsuarios",
                principalColumn: "UsuarioID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbImovel_tbPessoas_PessoaID",
                table: "tbImovel");

            migrationBuilder.DropForeignKey(
                name: "FK_tbImovel_tbTipoImovel_ImovelTipoID",
                table: "tbImovel");

            migrationBuilder.DropForeignKey(
                name: "FK_tbImovel_tbUsuarios_UsuarioID",
                table: "tbImovel");

            migrationBuilder.DropIndex(
                name: "IX_tbImovel_ImovelTipoID",
                table: "tbImovel");

            migrationBuilder.DropIndex(
                name: "IX_tbImovel_PessoaID",
                table: "tbImovel");

            migrationBuilder.DropIndex(
                name: "IX_tbImovel_UsuarioID",
                table: "tbImovel");

            migrationBuilder.AddColumn<int>(
                name: "TipoImovelImovelTipoID",
                table: "tbImovel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "pessoasPessoaID",
                table: "tbImovel",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "usuariosUsuarioID",
                table: "tbImovel",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_tbImovel_pessoasPessoaID",
                table: "tbImovel",
                column: "pessoasPessoaID");

            migrationBuilder.CreateIndex(
                name: "IX_tbImovel_TipoImovelImovelTipoID",
                table: "tbImovel",
                column: "TipoImovelImovelTipoID");

            migrationBuilder.CreateIndex(
                name: "IX_tbImovel_usuariosUsuarioID",
                table: "tbImovel",
                column: "usuariosUsuarioID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbImovel_tbPessoas_pessoasPessoaID",
                table: "tbImovel",
                column: "pessoasPessoaID",
                principalTable: "tbPessoas",
                principalColumn: "PessoaID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbImovel_tbTipoImovel_TipoImovelImovelTipoID",
                table: "tbImovel",
                column: "TipoImovelImovelTipoID",
                principalTable: "tbTipoImovel",
                principalColumn: "ImovelTipoID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbImovel_tbUsuarios_usuariosUsuarioID",
                table: "tbImovel",
                column: "usuariosUsuarioID",
                principalTable: "tbUsuarios",
                principalColumn: "UsuarioID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
