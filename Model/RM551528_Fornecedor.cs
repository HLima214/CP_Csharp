using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CP1_CSharp.Model
{
    public class RM551528_Fornecedor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdFornecedor { get; set; }

        public string nrCEP { get; set; }

        public string dsEndereco { get; set; }

        public string Estado { get; set; }

        public string Cidade {  get; set; }



    }
}
