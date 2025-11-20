using Entitys;
using MeuSistemaImobiliario.Models;
using Microsoft.EntityFrameworkCore;
using propertyCad.Domain.Entitys;

namespace propertyCad.Infraestrutura.Data
{
    public class DataDbContext : DbContext
    {
        public DataDbContext(DbContextOptions<DataDbContext> options) : base(options)
        {

        }

        internal DbSet<PessoaTipo> pessoaTipos { get; set; }
        internal DbSet<Pessoas> pessoas { get; set; }
        internal DbSet<Usuarios> usuarios { get; set; }
        internal DbSet<TipoImovel> tipoImovels { get; set; }
        internal DbSet<Imovel> imovels { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=localhost;DataBase=propertybd;Uid=root;Pwd=1234",
            new MySqlServerVersion(new Version(8, 0, 43)));

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
    }
}