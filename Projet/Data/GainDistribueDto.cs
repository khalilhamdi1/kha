using System.ComponentModel.DataAnnotations;

namespace Projet.Data
{

    // Étape 2 : Assurez-vous que le nom de la classe est bien "DistribuerGainsDto"
    public class DistribuerGainsDto
    {
        [Required]
        public int ProduitId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le montant de la vente doit être positif.")]
        public decimal MontantVenteReelle { get; set; }
    }

    // Assurez-vous que l'autre DTO est aussi dans ce fichier ou dans un autre fichier du même namespace
    public class GainDistribueDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public decimal MontantInvesti { get; set; }
        public decimal RetourBrut { get; set; }
        public decimal CommissionAdmin { get; set; }
        public decimal GainAjouteNet { get; set; }
        public decimal NouveauSoldePoints { get; set; }
    }
   
}
