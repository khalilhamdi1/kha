using System.ComponentModel.DataAnnotations;

namespace Projet.Data
{
    public class EmployeeUpdateDto
    {
        
        public string Name { get; set; }

        public string? Type_utilisateur { get; set; }

        public string Email { get; set; }


        public string Password { get; set; }

        public decimal? nb_point { get; set; }

    }
}
