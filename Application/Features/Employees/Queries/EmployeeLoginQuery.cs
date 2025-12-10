using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TalentoPlus.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace TalentoPlus.Application.Features.Employees.Queries
{
    // QUERY: Pide un token JWT para el login de empleado
    public record EmployeeLoginQuery(string UserName, string Password) : IRequest<string?>;

    // HANDLER: Verifica credenciales y genera el JWT
    public class EmployeeLoginQueryHandler : IRequestHandler<EmployeeLoginQuery, string?>
    {
        private readonly UserManager<Employee> _userManager;
        private readonly IConfiguration _config;

        public EmployeeLoginQueryHandler(UserManager<Employee> userManager, IConfiguration config)
        {
            _userManager = userManager;
            _config = config;
        }

        public async Task<string?> Handle(EmployeeLoginQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(request.UserName);

            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                return null; // Credenciales inválidas
            }

            // 1. Crear Claims (Id, Documento, Roles)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim("DocumentNumber", user.DocumentNumber)
                // Se pueden agregar roles del userManager
            };
            
            // 2. Generar el Token JWT
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT_KEY"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddHours(24);

            var token = new JwtSecurityToken(
                issuer: _config["JWT_ISSUER"],
                audience: _config["JWT_AUDIENCE"],
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}