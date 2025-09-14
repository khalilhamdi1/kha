using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Projet.Data;

namespace Projet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class expertJuridiqueController : ControllerBase
    {
        private readonly expertJuridiqueRepository _expertJuridiqueRepository;
        private readonly expertJuridiqueDbContext _expertJuridiqueDbContext;


        public expertJuridiqueController(expertJuridiqueRepository expertJuridiqueRepository, expertJuridiqueDbContext context)
        {
            _expertJuridiqueRepository = expertJuridiqueRepository;
            _expertJuridiqueDbContext = context;

        }

        [HttpPost]
        public async Task<ActionResult> AddexpertJuridique([FromBody] expertJuridique expert)
        {
            if (expert == null)
            {
                return BadRequest("L'objet expert juridique est vide.");
            }

            await _expertJuridiqueRepository.AddexpertJuridiqueAsync(expert);
            return CreatedAtAction(nameof(GetexpertJuridiqueById), new { id = expert.Id }, expert);
        }


        [HttpGet]

        public async Task<ActionResult> GetexpertJuridiqueList()
        {
            var expertJuridiqueList = await _expertJuridiqueRepository.GetAllexpertJuridiqueAsync();
            return Ok(expertJuridiqueList);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult> GetexpertJuridiqueById([FromRoute] int id)
        {
            var expertJuridique = await _expertJuridiqueRepository.GetexpertJuridiquesByIdAsync(id);
            return Ok(expertJuridique);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateexpertJuridique([FromRoute] int id, [FromBody] expertJuridique model)
        {
            await _expertJuridiqueRepository.UpdateexpertJuridiqueAsync(id, model);
            return Ok();
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult> DeleteexpertJuridique([FromRoute] int id)
        {
            await _expertJuridiqueRepository.DeleteexpertJuridiqueeAsnyc(id);
            return Ok();
        }


    }
}
