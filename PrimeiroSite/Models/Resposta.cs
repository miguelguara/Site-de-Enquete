using System.ComponentModel.DataAnnotations;

namespace PrimeiroSite.Models
{
    public class Resposta
    {
        [Required(ErrorMessage = "É necessário colocar seu Nome")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "Por favor preencha o campo de email")]
        [EmailAddress(ErrorMessage = "Não é um email valido, verifique se digitou corretamente")]
        public string Email { get; set; }
        [Required(ErrorMessage ="Você tem que enviar uma resposta")]
        public bool? Sim { get; set; }
    }
}