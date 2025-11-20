using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeuSistemaImobiliario.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tbPessoaTipo",
                columns: table => new
                {
                    PessoaTipoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descricao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbPessoaTipo", x => x.PessoaTipoID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tbTipoImovel",
                columns: table => new
                {
                    ImovelTipoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Descricao = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbTipoImovel", x => x.ImovelTipoID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tbUsuarios",
                columns: table => new
                {
                    UsuarioID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nome = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Login = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Senha = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AtualizadoEm = table.Column<DateOnly>(type: "date", nullable: false),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbUsuarios", x => x.UsuarioID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tbPessoas",
                columns: table => new
                {
                    PessoaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Cpf = table.Column<string>(type: "varchar(14)", maxLength: 14, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Nascimento = table.Column<DateOnly>(type: "date", nullable: false),
                    PessoaTipoID = table.Column<int>(type: "int", nullable: false),
                    UsuarioID = table.Column<int>(type: "int", nullable: false),
                    usuariosUsuarioID = table.Column<int>(type: "int", nullable: false),
                    AtualizadoEm = table.Column<DateOnly>(type: "date", nullable: false),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbPessoas", x => x.PessoaID);
                    table.ForeignKey(
                        name: "FK_tbPessoas_tbPessoaTipo_PessoaTipoID",
                        column: x => x.PessoaTipoID,
                        principalTable: "tbPessoaTipo",
                        principalColumn: "PessoaTipoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbPessoas_tbUsuarios_usuariosUsuarioID",
                        column: x => x.usuariosUsuarioID,
                        principalTable: "tbUsuarios",
                        principalColumn: "UsuarioID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tbImovel",
                columns: table => new
                {
                    ImovelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Endereco = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Valor = table.Column<float>(type: "float(19,2)", nullable: false),
                    Area = table.Column<float>(type: "float", nullable: false),
                    PessoaID = table.Column<int>(type: "int", nullable: true),
                    pessoasPessoaID = table.Column<int>(type: "int", nullable: true),
                    ImovelTipoID = table.Column<int>(type: "int", nullable: false),
                    TipoImovelImovelTipoID = table.Column<int>(type: "int", nullable: false),
                    AtualizadoEm = table.Column<DateOnly>(type: "date", nullable: false),
                    UsuarioID = table.Column<int>(type: "int", nullable: false),
                    usuariosUsuarioID = table.Column<int>(type: "int", nullable: false),
                    Disponivel = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbImovel", x => x.ImovelID);
                    table.ForeignKey(
                        name: "FK_tbImovel_tbPessoas_pessoasPessoaID",
                        column: x => x.pessoasPessoaID,
                        principalTable: "tbPessoas",
                        principalColumn: "PessoaID");
                    table.ForeignKey(
                        name: "FK_tbImovel_tbTipoImovel_TipoImovelImovelTipoID",
                        column: x => x.TipoImovelImovelTipoID,
                        principalTable: "tbTipoImovel",
                        principalColumn: "ImovelTipoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbImovel_tbUsuarios_usuariosUsuarioID",
                        column: x => x.usuariosUsuarioID,
                        principalTable: "tbUsuarios",
                        principalColumn: "UsuarioID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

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

            migrationBuilder.CreateIndex(
                name: "IX_tbPessoas_PessoaTipoID",
                table: "tbPessoas",
                column: "PessoaTipoID");

            migrationBuilder.CreateIndex(
                name: "IX_tbPessoas_usuariosUsuarioID",
                table: "tbPessoas",
                column: "usuariosUsuarioID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbImovel");

            migrationBuilder.DropTable(
                name: "tbPessoas");

            migrationBuilder.DropTable(
                name: "tbTipoImovel");

            migrationBuilder.DropTable(
                name: "tbPessoaTipo");

            migrationBuilder.DropTable(
                name: "tbUsuarios");
        }
    }
}
