using MediatR;
using Microsoft.AspNetCore.Mvc;
using TalentoPlus.Application.Features.Departments.Queries;
using TalentoPlus.Application.Features.Employees.Commands;
using TalentoPlus.Application.Features.Employees.Queries;

namespace TalentoPlus.Controllers
{
    [Route("api/public")]
    [ApiController]
    public class PublicController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Endpoint 1: Listar departamentos
        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _mediator.Send(new GetAllDepartmentsQuery());
            return Ok(result);
        }

        // Endpoint 2: Autoregistro de empleado (Envía Email)
        [HttpPost("register")]
        public async Task<IActionResult> AutoRegister([FromBody] RegisterEmployeeCommand command)
        {
            // La validación se hace a través de FluentValidation en la capa Application
            var employeeId = await _mediator.Send(command); 
            
            // Retorna 201 Created (o 200 OK)
            return StatusCode(201, new { Message = "Registro exitoso. Revisa tu correo de bienvenida.", EmployeeId = employeeId });
        }

        // Endpoint 3: Login de empleado (Retorna JWT)
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] EmployeeLoginQuery query)
        {
            var token = await _mediator.Send(query);
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized("Credenciales inválidas.");
            }
            return Ok(new { Token = token });
        }
    }
}