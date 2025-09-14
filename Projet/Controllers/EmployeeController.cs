using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Projet.Data;
using Projet.Dtos;
using Projet.Repositories;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AngularAuthYtAPI.Helpers; // Assurez-vous que ce using est présent

namespace Projet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public EmployeeController(EmployeeRepository employeeRepository, IMapper mapper, IConfiguration configuration)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] employeeCreateDto userObj)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _employeeRepository.DoesEmailExistAsync(userObj.Email))
                return Conflict(new { Message = "Email already exists." });

            if (userObj.IsAdmin && await _employeeRepository.DoesAnyAdminExistAsync())
                return Forbid("An administrator already exists and only one is allowed.");

            var employee = _mapper.Map<Employee>(userObj);

            // MISE À JOUR : Utilisation du PasswordHasher centralisé
            employee.Password = PasswordHasher.HashPassword(userObj.Password);

            await _employeeRepository.AddEmployeeAsync(employee);

            return Ok(new { Message = "User registered successfully!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var employee = await _employeeRepository.GetEmployeeByEmailAsync(loginDto.Email);

            // MISE À JOUR : Utilisation du PasswordHasher centralisé pour la vérification
            if (employee == null || !PasswordHasher.VerifyPassword(loginDto.Password, employee.Password))
            {
                return Unauthorized(new { Message = "Invalid email or password." });
            }

            var token = CreateJwt(employee);

            return Ok(new
            {
                Token = token,
                EmployeeId = employee.Id,
                EmployeeName = employee.Name,
                EmployeeEmail = employee.Email,
                Message = "Login successful!"
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployeeList()
        {
            var employeeList = await _employeeRepository.GetAllEmployeeAsync();
            return Ok(employeeList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateEmployee([FromRoute] int id, [FromBody] employeeCreateDto model)
        {
            await _employeeRepository.UpdateEmployeeAsync(id, model);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                await _employeeRepository.DeleteEmployeeAsync(id);
                return Ok(new { Message = "Employee deleted successfully." });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
        }

        private string CreateJwt(Employee employee)
        {
            var jwtTokenHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, employee.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString())
            };

            if (employee.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = credentials,
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var token = jwtTokenHandler.CreateToken(tokenDescriptor);
            return jwtTokenHandler.WriteToken(token);
        }
    }
}
