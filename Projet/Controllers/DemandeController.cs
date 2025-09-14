using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projet.Data;

namespace Projet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemandeController : ControllerBase
    {
        private readonly DemandeRepository _DemandeRepositoryRepository;
        private readonly DemandeDbContext _DemandeDbcontext;

        public DemandeController(DemandeRepository demandeRepositoryRepository, DemandeDbContext context)
        {
            _DemandeRepositoryRepository = demandeRepositoryRepository;
            _DemandeDbcontext = context;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetProduitById([FromRoute] int id)
        {
            var demande = await _DemandeRepositoryRepository.GetdemandeByIdAsync(id);
            if (demande == null)
            {
                return NotFound($"demande avec l'ID {id} non trouvé");
            }
            return Ok(demande);
        }

        [HttpGet]
        public async Task<ActionResult> GetAllDemandes()
        {
            try
            {
                var demandes = await _DemandeRepositoryRepository.GetAllDemandeAsync();
                return Ok(demandes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la récupération des demandes : {ex.Message}");
            }
        }


        [HttpPost]
        public async Task<ActionResult> Createdemande([FromForm] DemandeDTO dto)
        {
            // Validation des champs
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.email) || dto.image == null)
                return BadRequest("Champs obligatoires manquants ou fichier image absent.");

            if (dto.montantDemander < 0 )
                return BadRequest("Le montantDemander doit être > 0");

            try
            {
                // Création du dossier uploads s'il n'existe pas
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "demande");
                Directory.CreateDirectory(uploadsFolder);

                // Générer un nom unique pour le fichier
                var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.image.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Sauvegarde du fichier
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.image.CopyToAsync(stream);
                }

                // Création de l'entité Produit
                var demande = new Demande
                {
                    Name = dto.Name,
                    email = dto.email,

                    montantDemander = dto.montantDemander,
                    
                    image = uniqueFileName,
                    
                    
                };

                await _DemandeRepositoryRepository.AddDemandeAsync(demande);

                return Ok(new
                {
                    success = true,
                    demandId = demande.Id,
                    fileName = demande.image,
                    Montant = demande.montantDemander,
                    message = "Demande créé avec succès"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la création du demande : {ex.Message}");
            }
        }

        






        [HttpPut("{id}")]
        public async Task<ActionResult> Updatedemande(int id, [FromForm] DemandeDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.email))
                return BadRequest("Champs obligatoires manquants.");

            if (dto.montantDemander > 0 )
                return BadRequest("Le pourcentage doit être > 0 ");

        
            try
            {
                var demande = await _DemandeRepositoryRepository.GetdemandeByIdAsync(id);
                if (demande == null)
                    return NotFound("demande non trouvé.");

                // Mise à jour des champs texte
                demande.Name = dto.Name;
                demande.email = dto.email;
                demande.montantDemander = dto.montantDemander;
               

                // Si une nouvelle image est fournie
                if (dto.image != null)
                {
                    // Supprimer l'ancienne image si elle existe
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "demande");
                    var oldImagePath = Path.Combine(uploadsFolder, demande.image ?? "");

                    if (!string.IsNullOrEmpty(demande.image) && System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);

                    // Sauvegarde de la nouvelle image
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.image.FileName);
                    var newImagePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(newImagePath, FileMode.Create))
                    {
                        await dto.image.CopyToAsync(stream);
                    }

                    demande.image = uniqueFileName;
                }

                await _DemandeRepositoryRepository.UpdateDemandesAsync(id, demande);


                return Ok(new
                {
                    success = true,
                    demandeId = demande.Id,

                    message = "Demande mis à jour avec succès"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur lors de la mise à jour du Demande : {ex.Message}");
            }
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduit([FromRoute] int id)
        {
            try
            {
                await _DemandeRepositoryRepository.DeletedemandeAsnyc(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return NotFound($"Erreur lors de la suppression: {ex.Message}");
            }
        }
    }
}
