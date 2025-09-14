using System.ComponentModel.DataAnnotations;

namespace Projet.Dtos
{
    public class employeeCreateDto
    {
        [Required]
        public string Name { get; set; }

        public string? Type_utilisateur { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public decimal? nb_point { get; set; }

        public bool IsAdmin { get; set; }
    }
}