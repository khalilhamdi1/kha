using Microsoft.AspNetCore.Http;
using System;

namespace Projet.Data
{
    public class ProduitCreateDto
    {
        public int id { get; set; }
        public string nom { get; set; }
        public string description { get; set; }
        public decimal pourcentage { get; set; }
        public int montant { get; set; }
        public DateTime dateDeDebut { get; set; }
        public DateTime dateDeFin { get; set; }
        public IFormFile? imageFile { get; set; }
        public IFormFile? cinFile { get; set; }
        
        public string CreatedByUserId { get; set; } // Doit être fourni par le frontend
        
    }
} 