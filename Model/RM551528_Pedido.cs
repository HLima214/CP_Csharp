using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_CSharp.Model
{
    public class RM551528_Pedido
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idPedido { get; set; }

        public DateTime dataPedido { get; set; }

        public decimal valorTotal { get; set; }
    }
}
