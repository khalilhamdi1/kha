using Microsoft.AspNetCore.Mvc;
using Projet.Data;
using AngularAuthYtAPI.Helpers;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Projet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string HashToken(string token)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto model)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email == model.Email);
            if (employee == null)
            {
                return Ok(new { message = "Si un compte avec cet email existe, un lien de réinitialisation a été envoyé." });
            }

            var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            var hashedToken = HashToken(token);

            employee.ResetPasswordToken = hashedToken;
            employee.ResetPasswordTokenExpires = DateTime.UtcNow.AddMinutes(15);
            employee.ResetPasswordTokenUsed = false;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            var resetLink = $"http://localhost:4200/reset-password/{token}";

            // En production, cette partie doit être remplacée par un service d'envoi d'email.
            return Ok(new { message = "Lien de réinitialisation généré (pour test)", link = resetLink });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            var hashedToken = HashToken(model.Token);

            var employee = await _context.Employees.FirstOrDefaultAsync(
                e => e.ResetPasswordToken == hashedToken &&
                     e.ResetPasswordTokenExpires > DateTime.UtcNow &&
                     e.ResetPasswordTokenUsed == false
            );

            if (employee == null)
            {
                return BadRequest(new { message = "Token invalide, expiré ou déjà utilisé." });
            }

            // Utilisation correcte du PasswordHasher centralisé
            employee.Password = PasswordHasher.HashPassword(model.Password);
            employee.ResetPasswordToken = null;
            employee.ResetPasswordTokenExpires = null;
            employee.ResetPasswordTokenUsed = true;

            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Le mot de passe a été réinitialisé avec succès." });
        }

        [HttpPost("verify-token")]
        public async Task<IActionResult> VerifyToken([FromBody] VerifyTokenDto model)
        {
            var hashedToken = HashToken(model.Token);

            var employee = await _context.Employees.FirstOrDefaultAsync(
                e => e.ResetPasswordToken == hashedToken &&
                     e.ResetPasswordTokenExpires > DateTime.UtcNow &&
                     e.ResetPasswordTokenUsed == false
            );

            if (employee == null)
            {
                return BadRequest(new { message = "Lien invalide ou expiré. Veuillez refaire une demande." });
            }

            return Ok(new { message = "Token valide", email = employee.Email });
        }
    }

    // DTOs
    public class ForgotPasswordDto { public string Email { get; set; } }
    public class ResetPasswordDto { public string Token { get; set; } public string Password { get; set; } }
    public class VerifyTokenDto { public string Token { get; set; } }
}
