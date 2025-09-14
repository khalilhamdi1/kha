using Microsoft.AspNetCore.Mvc;
using Projet.Data;
using Projet.Dtos;
using Projet.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvestissementController : ControllerBase
    {
        private readonly InvestissementRepository _repository;

        public InvestissementController(InvestissementRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Récupère tous les investissements.
        /// </summary>
        /// <returns>Une liste d'investissements.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<InvestissementDto>>> GetAllInvestissements()
        {
            var investissements = await _repository.GetAllAsync();

            // Mapper les entités vers des DTOs pour la réponse
            var responseDtos = investissements.Select(inv => new InvestissementDto
            {
                Id = inv.Id,
                EmployeeId = inv.EmployeeId,
                ProduitId = inv.ProduitId,
                MontantInvesti = inv.MontantInvesti,
                DateInvestissement = inv.DateInvestissement
            });

            return Ok(responseDtos);
        }




        ////
        [HttpGet("details")] // Nouvelle route : api/investissement/details
        [ProducesResponseType(typeof(IEnumerable<InvestissementDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<InvestissementDto>>> GetAllInvestissementsWithDetails()
        {
            var investissements = await _repository.GetAllWithDetailsAsync();

            // Mapper les entités vers le nouveau DTO pour la réponse
            var responseDtos = investissements.Select(inv => new InvestissementDto
            {
                Id = inv.Id,
                MontantInvesti = inv.MontantInvesti,
                DateInvestissement = inv.DateInvestissement,
                EmployeeId=inv.EmployeeId,
                ProduitId=inv.ProduitId,
                // Utilise les propriétés de navigation pour obtenir les noms
                // Ajout d'une vérification pour éviter les erreurs si l'employé ou le produit a été supprimé
                NameEmployee = inv.Employee?.Name ?? "Employé inconnu",
                NameProduit = inv.Produit?.nom ?? "Produit inconnu"
            });

            return Ok(responseDtos);
        }

        /// <summary>
        /// Crée un nouvel investissement pour un employé dans un produit.
        /// </summary>
        /// <param name="dto">Les données de l'investissement à créer.</param>
        /// <returns>L'investissement nouvellement créé.</returns>
        /// <summary>
        /// Crée un nouvel investissement.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(InvestissementDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<InvestissementDto>> CreerInvestissement([FromBody] InvestissementCreateDto dto)
        {
            if (dto.MontantInvesti <= 0)
            {
                return BadRequest("Le montant investi doit être un nombre positif.");
            }

            var employee = await _repository.GetEmployeeByIdAsync(dto.EmployeeId);
            if (employee == null)
            {
                return NotFound($"L'employé avec l'ID {dto.EmployeeId} est introuvable.");
            }

            if (employee.nb_point < dto.MontantInvesti)
            {
                return BadRequest("Solde de points insuffisant pour réaliser cet investissement.");
            }

            var investissement = new Investissement
            {
                EmployeeId = dto.EmployeeId,
                ProduitId = dto.ProduitId,
                MontantInvesti = dto.MontantInvesti,
                DateInvestissement = DateTime.UtcNow
            };

            var newInvestissement = await _repository.AjouterInvestissementAsync(investissement);

            employee.nb_point -= dto.MontantInvesti;
            await _repository.UpdateEmployeeAsync(employee);

            decimal? commissionAdmin = null;
            decimal? commissionPromoteur = null;

            if (newInvestissement.Produit != null && newInvestissement.Produit.pourcentage == 100)
            {
                string promoteurIdString = newInvestissement.Produit.CreatedByUserId;
                if (!int.TryParse(promoteurIdString, out int promoteurId))
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Data error: Product creator's ID ('{promoteurIdString}') is not valid.");
                }

                const int adminId = 1;
                var admin = await _repository.GetEmployeeByIdAsync(adminId);
                var promoteur = await _repository.GetEmployeeByIdAsync(promoteurId);

                if (admin == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Config error: Admin with ID {adminId} not found.");
                }
                if (promoteur == null)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, $"Config error: Promoter with ID {promoteurId} not found.");
                }

                commissionAdmin = newInvestissement.Produit.montant * 0.02m;
                commissionPromoteur = newInvestissement.Produit.montant * 0.98m;

                admin.nb_point += commissionAdmin;
                await _repository.UpdateEmployeeAsync(admin);

                promoteur.nb_point += commissionPromoteur;
                await _repository.UpdateEmployeeAsync(promoteur);
            }

            var responseDto = new InvestissementDto
            {
                Id = newInvestissement.Id,
                EmployeeId = newInvestissement.EmployeeId,
                ProduitId = newInvestissement.ProduitId,
                MontantInvesti = newInvestissement.MontantInvesti,
                DateInvestissement = newInvestissement.DateInvestissement,
                pourcentage = newInvestissement.Produit.pourcentage,
                montant = newInvestissement.Produit.montant,
                CommissionAdmin = commissionAdmin,
                CommissionPromoteur = commissionPromoteur
            };

            return CreatedAtAction(nameof(GetAllInvestissements), new { id = responseDto.Id }, responseDto);
        }

        /*[HttpGet("employee/{employeeId}")] // Nouvelle route : api/investissement/employee/5
        [ProducesResponseType(typeof(IEnumerable<InvestissementDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<InvestissementDto>>> GetInvestissementsByEmployeeId(int employeeId)
        {
            var investissements = await _repository.GetByEmployeeIdWithDetailsAsync(employeeId);

            // Optionnel : vérifier si l'employé existe même s'il n'a pas d'investissements
            // Si vous voulez retourner 404 si l'employé lui-même n'existe pas.
            // var employeeExists = await _repository.GetEmployeeByIdAsync(employeeId);
            // if (employeeExists == null)
            // {
            //     return NotFound($"L'employé avec l'ID {employeeId} est introuvable.");
            // }

            // Mapper les entités vers le DTO pour la réponse
            var responseDtos = investissements.Select(inv => new InvestissementDto
            {
                Id = inv.Id,
                MontantInvesti = inv.MontantInvesti,
                DateInvestissement = inv.DateInvestissement,
                EmployeeId = inv.EmployeeId,
                ProduitId = inv.ProduitId,
                NameEmployee = inv.Employee?.Name ?? "N/A",
                NameProduit = inv.Produit?.nom ?? "Produit inconnu"
            });

            return Ok(responseDtos); // Retournera une liste vide si l'employé n'a pas d'investissements
        }*/

        [HttpGet("employee/{employeeId}")]
        [ProducesResponseType(typeof(IEnumerable<InvestissementDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<InvestissementDto>>> GetInvestissementsByEmployeeId(int employeeId)
        {
            var investissements = await _repository.GetByEmployeeIdWithDetailsAsync(employeeId);

            if (investissements == null || !investissements.Any())
            {
                return Ok(new List<InvestissementDto>());
            }

            var responseDtos = new List<InvestissementDto>();

            foreach (var inv in investissements)
            {
                var totalInvestiSurProduit = await _repository.GetTotalInvestiPourProduitAsync(inv.ProduitId);

                var dto = new InvestissementDto
                {
                    Id = inv.Id,
                    MontantInvesti = inv.MontantInvesti,
                    DateInvestissement = inv.DateInvestissement,
                    EmployeeId = inv.EmployeeId,
                    ProduitId = inv.ProduitId,
                    NameEmployee = inv.Employee?.Name ?? "N/A",
                    NameProduit = inv.Produit?.nom ?? "Produit inconnu",
                    PourcentageDuProduit = (totalInvestiSurProduit > 0)
                                             ? ((double)inv.MontantInvesti / (double)totalInvestiSurProduit) * 100
                                             : 0,

                    // =================================================================
                    // NOUVEAU : On lit le gain sauvegardé depuis la base de données
                    GainAjouteNet = inv.GainNetRealise
                    // =================================================================
                };

                responseDtos.Add(dto);
            }

            return Ok(responseDtos);
        }

        [HttpPost("distribuer-gains")]
        public async Task<IActionResult> DistribuerGains([FromBody] DistribuerGainsDto dto)
        {
            var produit = await _repository.GetProduitAvecInvestisseursAsync(dto.ProduitId);

            if (produit == null) return NotFound($"Produit avec l'ID {dto.ProduitId} introuvable.");
            if (produit.EstVendu) return BadRequest("Les gains pour ce produit ont déjà été distribués.");
            if (produit.Investissements == null || !produit.Investissements.Any()) return BadRequest("Ce produit n'a aucun investisseur.");

            var totalInvesti = produit.Investissements.Sum(i => i.MontantInvesti);
            if (totalInvesti == 0) return BadRequest("Le montant total investi dans ce produit est de zéro.");

            var resultatsDistribution = new List<GainDistribueDto>();
            const decimal TAUX_COMMISSION = 0.20m;
            decimal totalCommissionPourAdmin = 0m;

            foreach (var investissement in produit.Investissements)
            {
                var partInvestisseur = investissement.MontantInvesti / totalInvesti;
                var retourBrut = dto.MontantVenteReelle * partInvestisseur;
                var commissionAdmin = retourBrut * TAUX_COMMISSION;
                var gainNet = retourBrut - commissionAdmin;

                totalCommissionPourAdmin += commissionAdmin;

                // --- Calcul explicite du nouveau solde pour plus de clarté ---

                // 1. On calcule le nouveau solde dans une variable
                var nouveauSolde = investissement.Employee.nb_point.Value + gainNet;

                // 2. On met à jour l'objet employé avec cette nouvelle valeur
                investissement.Employee.nb_point = nouveauSolde;

                // On sauvegarde le gain et la date dans l'investissement
                investissement.GainNetRealise = gainNet - investissement.MontantInvesti; // Le gain réel est le retour net MOINS la mise
                

                resultatsDistribution.Add(new GainDistribueDto
                {
                    EmployeeId = investissement.EmployeeId,
                    EmployeeName = investissement.Employee.Name,
                    MontantInvesti = investissement.MontantInvesti,
                    RetourBrut = retourBrut,
                    CommissionAdmin = commissionAdmin,
                    GainAjouteNet = gainNet,
                    // 3. On utilise la variable explicite pour la réponse
                    NouveauSoldePoints = nouveauSolde
                });
            }

            var admin = await _repository.GetEmployeeByIdAsync(1);
            if (admin != null)
            {
                admin.nb_point += totalCommissionPourAdmin;
            }
            else
            {
                return StatusCode(500, "Erreur critique : L'employé administrateur (ID 1) est introuvable.");
            }

            produit.EstVendu = true;
            await _repository.SaveChangesAsync();

            return Ok(resultatsDistribution);
        }

        /*[HttpPost("distribuer-gains")]
        public async Task<IActionResult> DistribuerGains([FromBody] DistribuerGainsDto dto)
        {
            // --- 1. Validation et récupération des données (INCHANGÉ) ---
            var produit = await _repository.GetProduitAvecInvestisseursAsync(dto.ProduitId);

            if (produit == null) return NotFound($"Produit avec l'ID {dto.ProduitId} introuvable.");
            if (produit.EstVendu) return BadRequest("Les gains pour ce produit ont déjà été distribués.");
            if (produit.Investissements == null || !produit.Investissements.Any()) return BadRequest("Ce produit n'a aucun investisseur.");

            var totalInvesti = produit.Investissements.Sum(i => i.MontantInvesti);
            if (totalInvesti == 0) return BadRequest("Le montant total investi dans ce produit est de zéro.");

            var resultatsDistribution = new List<GainDistribueDto>();
            const decimal TAUX_COMMISSION = 0.20m; // On définit la commission de 20%

            // --- 2. NOUVELLE LOGIQUE DE CALCUL ET DISTRIBUTION ---
            foreach (var investissement in produit.Investissements)
            {
                // Calcul de la part de l'investisseur (ex: 700 / 1000 = 0.7)
                var partInvestisseur = investissement.MontantInvesti / totalInvesti;

                // a) Calculer le retour brut basé sur le PRIX DE VENTE TOTAL
                // ex: 2000 * 0.7 = 1400
                var retourBrut = dto.MontantVenteReelle * partInvestisseur;

                // b) Calculer la commission de l'admin sur ce retour brut
                // ex: 1400 * 0.20 = 280
                var commissionAdmin = retourBrut * TAUX_COMMISSION;

                // c) Calculer le gain net final pour l'investisseur
                // ex: 1400 - 280 = 1120
                var gainNet = retourBrut - commissionAdmin;

                // d) Mettre à jour le solde de points de l'employé
                investissement.Employee.nb_point += gainNet;

                // e) Préparer la réponse détaillée
                resultatsDistribution.Add(new GainDistribueDto
                {
                    EmployeeId = investissement.EmployeeId,
                    EmployeeName = investissement.Employee.Name,
                    MontantInvesti = investissement.MontantInvesti,
                    RetourBrut = retourBrut,
                    CommissionAdmin = commissionAdmin,
                    GainAjouteNet = gainNet,
                    NouveauSoldePoints = investissement.Employee.nb_point.Value
                });
            }

            // --- 3. Clôture du produit et sauvegarde (INCHANGÉ) ---
            produit.EstVendu = true;
            await _repository.SaveChangesAsync();

            return Ok(resultatsDistribution);
        }*/

        /// <summary>
        /// Supprime un investissement par son ID.
        /// </summary>
        /// <param name="id">L'ID de l'investissement à supprimer.</param>
        /// <returns>Une réponse sans contenu si la suppression réussit.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteInvestissement(int id)
        {
            // --- 1. Vérifier si l'investissement existe ---
            var investissement = await _repository.GetByIdAsync(id);
            if (investissement == null)
            {
                return NotFound($"Aucun investissement trouvé avec l'ID {id}.");
            }

            // --- 2. Récupérer l'employé associé pour lui restituer les points ---
            var employee = await _repository.GetEmployeeByIdAsync(investissement.EmployeeId);
            if (employee != null)
            {
                // Restituer le montant investi aux points de l'employé
                employee.nb_point += investissement.MontantInvesti;
                await _repository.UpdateEmployeeAsync(employee);
                // Note : UpdateEmployeeAsync doit juste marquer l'entité comme modifiée.
                // Le SaveChangesAsync final s'occupera de la transaction.
            }
            // Si l'employé n'existe plus, on supprime quand même l'investissement.
            // Vous pourriez ajouter une logique de log ici si nécessaire.

            // --- 3. Supprimer l'investissement ---
            await _repository.DeleteAsync(investissement);

            // --- 4. Retourner une réponse de succès ---
            // 204 No Content est la réponse standard pour une suppression réussie.
            return NoContent();
        }



    }
}