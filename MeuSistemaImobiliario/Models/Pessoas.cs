using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Entitys
{
[Table("tbPessoas")]
public class Pessoas
{
    [Key]
    public int PessoaID { get;  set; }

    [MaxLength(200)]
    [Required]
    public string Name { get;  set; }

    [MaxLength(14)]
    [Required]
    public string Cpf { get;  set; }

    [Required]
    public DateOnly Nascimento { get;  set; }

    [Required]
    public int PessoaTipoID { get;  set; }       // FK
    public PessoaTipo PessoaTipo { get;  set; }  // Navegação

    [Required]
    public int UsuarioID { get;  set; }     // FK opcional
    public Usuarios Usuario { get;  set; } // Navegação (opcional)

    [Required]
    public DateOnly AtualizadoEm { get;  set; }

    [Required]
    public bool Ativo { get;  set; }


        public Pessoas()
        {
            
        }
       

}

}