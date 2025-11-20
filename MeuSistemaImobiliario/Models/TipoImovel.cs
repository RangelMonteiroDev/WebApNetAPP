using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace propertyCad.Domain.Entitys
{
    [Table("tbTipoImovel")]
    public class TipoImovel
    {
        [Key]
        public int ImovelTipoID { get; private set; }

        [MaxLength(200)]
        [Required]
        public string Descricao { get; private set; }


        public TipoImovel()
        {
            
        }

    }
}