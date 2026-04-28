using System.ComponentModel.DataAnnotations;
namespace CadastroEstudanteApi.Models
{
    public class Estudante
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "O nome do estudante é obrigatório.")]
        public string Nome { get; set; }
        
    }
}