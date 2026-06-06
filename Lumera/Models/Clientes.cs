using System.ComponentModel.DataAnnotations;

namespace Lumera.Models
{
    public class Clientes
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = string.Empty;

        public string? Telefone { get; set; }

        public string? Email { get; set; }

        public string? Cpf { get; set; }
    }
}