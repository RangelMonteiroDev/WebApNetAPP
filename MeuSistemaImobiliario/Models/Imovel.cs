using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Entitys;

namespace propertyCad.Domain.Entitys
{
   [Table("tbImovel")]
    public class Imovel
    {
        [Key]
        public int ImovelID { get; set; }

        [MaxLength(200)]
        [Required]
        public string Endereco { get; set; }

        [Column(TypeName = "float(19,2)")]
        [Required]
        public decimal Valor { get; set; }

        [Column]
        public float Area { get;  set; }

        public int? PessoaID { get; set; }       // FK
        public Pessoas? Pessoa { get; set; }    // Navegação

        [Required]
        public int ImovelTipoID { get; set; }    // FK
        public TipoImovel ImovelTipo { get; set; } // Navegação

        [Required]
        public DateOnly AtualizadoEm { get; set; }

        [Required]
        public int UsuarioID { get; set; }        // FK
        public Usuarios Usuario { get; set; }      // Navegação

        [Required]
        public bool Disponivel { get; set; }

        public Imovel()
        {
            
        }

        

    }


}