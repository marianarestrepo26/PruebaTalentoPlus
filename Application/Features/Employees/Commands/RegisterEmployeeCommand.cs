using MediatR;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace TalentoPlus.Application.Features.Employees.Commands
{
    // COMMAND: Datos de entrada para el autoregistro
    public record RegisterEmployeeCommand(string DocumentNumber, string FirstName, string LastName, string PersonalEmail, string Password, int DepartmentId, int JobTitleId, int EducationLevelId, string ProfessionalProfile) : IRequest<string>;
    
    // HANDLER: Lógica del autoregistro
    public class RegisterEmployeeCommandHandler : IRequestHandler<RegisterEmployeeCommand, string>
    {
        private readonly UserManager<Employee> _userManager;
        private readonly IEmailService _emailService;

        public RegisterEmployeeCommandHandler(UserManager<Employee> userManager, IEmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        public async Task<string> Handle(RegisterEmployeeCommand request, CancellationToken cancellationToken)
        {
            // 1. Crear el nuevo empleado
            var employee = new Employee
            {
                DocumentNumber = request.DocumentNumber,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PersonalEmail = request.PersonalEmail,
                // Usamos DocumentNumber como UserName para Login de la API (configurable)
                UserName = request.DocumentNumber, 
                Email = request.PersonalEmail,
                HireDate = DateTime.Today,
                Salary = 0, // Inicialmente 0, el Admin lo completa
                IsActive = true,
                DepartmentId = request.DepartmentId,
                JobTitleId = request.JobTitleId,
                EducationLevelId = request.EducationLevelId,
                ProfessionalProfile = request.ProfessionalProfile
            };

            var result = await _userManager.CreateAsync(employee, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Error al registrar empleado: {errors}");
            }
            
            // 2. Enviar el correo de bienvenida (Requisito)
            await _emailService.SendWelcomeEmailAsync(employee.PersonalEmail, employee.FirstName);

            return employee.Id;
        }
    }
}