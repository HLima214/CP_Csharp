using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_CSharp.Model
{
    public class RM551528_Produto
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idProduto { get; set; }

        public string nmProduto { get; set; }
        public decimal preco {  get; set; }
    }
}
