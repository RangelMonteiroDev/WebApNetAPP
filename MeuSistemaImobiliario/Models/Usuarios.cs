using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Entitys
{
    [Table("tbUsuarios")]
    public class Usuarios
    {
    [Key]
    public int UsuarioID { get;  set; }  // PK obrigatória

    [MaxLength(200)]
    [Required]
    public string Nome { get;  set; }

    [MaxLength(50)]
    [Required]
    public string Login { get;  set; }

    [MaxLength(255)]
    [Required]
    public string Senha { get;  set; }

    [Required]
    public DateOnly AtualizadoEm { get;  set; }

    [Required]
    public bool Ativo { get;  set; }


    public Usuarios()
        {
            
        }

        
}

}