using System.ComponentModel.DataAnnotations;

namespace RecuperacionJoaquinAPI.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public int Edad { get; set; }
        [Required]
        public string Correo { get; set; }
    }
}
