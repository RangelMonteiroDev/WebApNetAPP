using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Entitys
{
    [Table("tbPessoaTipo")]
    public class PessoaTipo
    {
        [Key]
        public int PessoaTipoID { get; private set; }

        [MaxLength(200)]
        [Required]
        public string Descricao { get; private set; }

        public PessoaTipo()
        {
            
        }
        

    }
}