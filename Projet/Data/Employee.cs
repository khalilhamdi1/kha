using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Projet.Data
{
    public class Employee
    {
        [Key] // Good practice to explicitly define the primary key
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Type_utilisateur { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }    

        public decimal? nb_point { get; set; }

        public bool IsAdmin { get; set; }

        // Ajouts pour la réinitialisation du mot de passe
        public string? ResetPasswordToken { get; set; }
        public DateTime? ResetPasswordTokenExpires { get; set; }
        public bool ResetPasswordTokenUsed { get; set; } = false;

        // Initialize collections to prevent null reference errors
        public ICollection<Investissement> Investissements { get; set; } = new List<Investissement>();
    }
}