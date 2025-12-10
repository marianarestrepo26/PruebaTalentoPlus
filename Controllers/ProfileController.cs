using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Security.Claims;

namespace TalentoPlus.Controllers
{
    // Protegido por JWT (AuthenticationSchemes especifica el tipo de auth a usar)
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] 
    [Route("api/profile")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProfileController(IMediator mediator)
        {
            _mediator = mediator;
        }
        
        // 1. Consultar su información
        [HttpGet]
        public async Task<IActionResult> GetMyProfile()
        {
            // Obtener el ID del empleado desde el token JWT
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(employeeId))
            {
                return Unauthorized();
            }

            // Usar una Query de Application
            // var query = new GetEmployeeProfileQuery(employeeId);
            // var result = await _mediator.Send(query);
            
            // Reemplazo por mock para no incluir toda la lógica de Query
            var result = new { Id = employeeId, Message = "Datos del empleado consultados correctamente (MOCK)" };

            return Ok(result);
        }

        // 2. Descargar su Hoja de Vida en PDF
        [HttpGet("cv-pdf")]
        public async Task<IActionResult> DownloadCvPdf()
        {
            var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Usar una Query de Application que llama a IPdfService
            // var query = new GenerateCvPdfQuery(employeeId);
            // var pdfBytes = await _mediator.Send(query);
            
            // Reemplazo por mock
            var pdfBytes = new byte[] { 0x25, 0x50, 0x44, 0x46 }; // MOCK de un PDF
            
            return File(pdfBytes, "application/pdf", $"HojaDeVida_{employeeId}.pdf");
        }
    }
}