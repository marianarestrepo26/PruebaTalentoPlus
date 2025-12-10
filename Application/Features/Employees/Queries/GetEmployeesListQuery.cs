using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TalentoPlus.Application.Features.Employees.Queries
{
    public record GetEmployeesListQuery() : IRequest<List<EmployeeListDto>>;

    public class GetEmployeesListQueryHandler : IRequestHandler<GetEmployeesListQuery, List<EmployeeListDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetEmployeesListQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<List<EmployeeListDto>> Handle(GetEmployeesListQuery request, CancellationToken cancellationToken)
        {
            // Carga todos los empleados con sus relaciones (JOIN implícito)
            return await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.JobTitle)
                .Select(e => new EmployeeListDto
                {
                    Id = e.Id,
                    FullName = $"{e.FirstName} {e.LastName}",
                    DocumentNumber = e.DocumentNumber,
                    DepartmentName = e.Department.Name,
                    JobTitleName = e.JobTitle.Name,
                    Salary = e.Salary,
                    HireDate = e.HireDate,
                    IsActive = e.IsActive
                })
                .ToListAsync(cancellationToken);
        }
    }
}