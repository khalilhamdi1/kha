using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projet.Data;

namespace Projet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduitController : ControllerBase
    {
        private readonly ProduitRepository _produitRepository;

        // Le constructeur a été simplifié pour n'injecter que le Repository,
        // car c'est lui qui gère l'accès aux données.
        public ProduitController(ProduitRepository produitRepository)
        {
            _produitRepository = produitRepository;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetProduitById([FromRoute] int id)
        {
            var produit = await _produitRepository.GetProduitByIdAsync(id);
            if (produit == null)
            {
                return NotFound($"Produit avec l'ID {id} non trouvé");
            }
            return Ok(produit);
        }

        // --- NOUVELLES ROUTES POUR LISTER LES PRODUITS PAR STATUT ---

        /// <summary>
        /// Récupère la liste des produits en attente d'approbation initiale.
        /// </summary>
        [HttpGet("pending-initial")]
        public async Task<ActionResult> GetPendingInitialProduits()
        {
            var pendingProduits = await _produitRepository.GetProduitsByStatusAsync(ProduitStatus.PendingInitial);
            return Ok(pendingProduits);
        }

        /// <summary>
        /// Récupère la liste des produits qui ont passé l'approbation initiale et attendent l'approbation finale.
        /// </summary>
        [HttpGet("pending-final")]
        public async Task<ActionResult> GetPendingFinalProduits()
        {
            var pendingProduits = await _produitRepository.GetProduitsByStatusAsync(ProduitStatus.PendingFinal);
            return Ok(pendingProduits);
        }

        /// <summary>
        /// Récupère la liste de tous les produits qui ont été entièrement approuvés.
        /// </summary>
        [HttpGet("approved")]
        public async Task<ActionResult> GetApprovedProduits()
        {
            var approvedProduits = await _produitRepository.GetProduitsByStatusAsync(ProduitStatus.Approved);
            return Ok(approvedProduits);
        }

        /// <summary>
        /// Récupère la liste de tous les produits qui ont été rejetés.
        /// </summary>
        [HttpGet("rejected")]
        public async Task<ActionResult> GetRejectedProduits()
        {
            var rejectedProduits = await _produitRepository.GetProduitsByStatusAsync(ProduitStatus.Rejected);
            return Ok(rejectedProduits);
        }

        /// <summary>
        /// Crée un nouveau produit. Le statut sera automatiquement "PendingInitial".
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> CreateProduit([FromForm] ProduitCreateDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.nom) || dto.imageFile == null || dto.cinFile == null)
            {
                return BadRequest("Champs obligatoires manquants ou un fichier est absent (image, CIN).");
            }

            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Upload");
                Directory.CreateDirectory(uploadsFolder);
                var cinFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "cin");
                Directory.CreateDirectory(cinFolder);

                var imageFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.imageFile.FileName);
                var imagePath = Path.Combine(uploadsFolder, imageFileName);
                using (var stream = new FileStream(imagePath, FileMode.Create))
                {
                    await dto.imageFile.CopyToAsync(stream);
                }

                var cinFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.cinFile.FileName);
                var cinPath = Path.Combine(cinFolder, cinFileName);
                using (var stream = new FileStream(cinPath, FileMode.Create))
                {
                    await dto.cinFile.CopyToAsync(stream);
                }

                var produit = new Produit
                {
                    nom = dto.nom,
                    description = dto.description,
                    montant = dto.montant,
                    pourcentage = dto.pourcentage,
                    dateDeDebut = dto.dateDeDebut,
                    dateDeFin = dto.dateDeFin,
                    CreatedByUserId = dto.CreatedByUserId,
                    image = imageFileName,
                    cin = cinFileName,
                    // Le statut par défaut est défini sur "PendingInitial" dans le modèle Produit
                };

                await _produitRepository.AddProduitAsync(produit);

                return Ok(new
                {
                    success = true,
                    produitId = produit.Id,
                    message = "Produit créé avec succès. En attente d'approbation initiale."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur lors de la création du produit : {ex.Message}");
            }
        }

        // --- NOUVELLES ROUTES D'APPROBATION ET DE REJET ---

        /// <summary>
        /// Approuve initialement un produit. Le statut passe de "PendingInitial" à "PendingFinal".
        /// </summary>
        [HttpPatch("{id}/approve-initial")]
        public async Task<ActionResult> ApproveInitial(int id)
        {
            try
            {
                await _produitRepository.ApproveInitialAsync(id);
                return Ok(new { success = true, message = "Produit accepté initialement. En attente de l'approbation finale." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Approuve finalement un produit. Le statut passe de "PendingFinal" à "Approved".
        /// </summary>
        [HttpPatch("{id}/approve-final")]
        public async Task<ActionResult> ApproveFinal(int id)
        {
            try
            {
                await _produitRepository.ApproveFinalAsync(id);
                return Ok(new { success = true, message = "Produit approuvé finallement." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Rejette un produit qui est en attente (initiale ou finale). Le statut passe à "Rejected".
        /// </summary>
        [HttpPatch("{id}/reject")]
        public async Task<ActionResult> RejectProduit(int id)
        {
            try
            {
                await _produitRepository.RejectProduitAsync(id);
                return Ok(new { success = true, message = "Produit rejeté." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Met à jour les informations d'un produit existant.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduit(int id, [FromForm] ProduitCreateDto dto)
        {
            // Valider les entrées
            if (dto == null || string.IsNullOrWhiteSpace(dto.nom) || string.IsNullOrWhiteSpace(dto.description))
                return BadRequest("Champs obligatoires manquants.");

            try
            {
                var produit = await _produitRepository.GetProduitByIdAsync(id);
                if (produit == null)
                    return NotFound("Produit non trouvé.");

                // Mettre à jour les champs
                produit.nom = dto.nom;
                produit.description = dto.description;
                produit.montant = dto.montant;
                produit.pourcentage = dto.pourcentage;
                produit.dateDeDebut = dto.dateDeDebut;
                produit.dateDeFin = dto.dateDeFin;

                // Gérer le remplacement de l'image si un nouveau fichier est fourni
                if (dto.imageFile != null)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Upload");
                    if (!string.IsNullOrEmpty(produit.image) && System.IO.File.Exists(Path.Combine(uploadsFolder, produit.image)))
                    {
                        System.IO.File.Delete(Path.Combine(uploadsFolder, produit.image));
                    }
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.imageFile.FileName);
                    var newImagePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var stream = new FileStream(newImagePath, FileMode.Create))
                    {
                        await dto.imageFile.CopyToAsync(stream);
                    }
                    produit.image = uniqueFileName;
                }

                await _produitRepository.UpdateProduitAsync(id, produit);

                return Ok(new
                {
                    success = true,
                    produitId = produit.Id,
                    message = "Produit mis à jour avec succès"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la mise à jour du produit : {ex.Message}");
            }
        }

        /// <summary>
        /// Supprime un produit de la base de données.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduit([FromRoute] int id)
        {
            await _produitRepository.DeleteProduitAsync(id);
            return Ok(new { success = true, message = "Produit supprimé avec succès." });
        }

        /// <summary>
        /// Récupère tous les produits créés par un employé spécifique.
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult> GetProduitsByEmployeeId([FromRoute] string employeeId)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                return BadRequest("L'ID de l'employé est requis");
            }

            try
            {
                var produits = await _produitRepository.GetProduitsByEmployeeIdAsync(employeeId);
                return Ok(produits);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur : {ex.Message}");
            }
        }

    }
}