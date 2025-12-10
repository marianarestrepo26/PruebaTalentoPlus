using MediatR;
using TalentoPlus.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application.Features.Departments.Queries
{
    public record DepartmentDto(int Id, string Name);

    // QUERY: Pedido de todos los departamentos
    public record GetAllDepartmentsQuery() : IRequest<List<DepartmentDto>>;

    // HANDLER: Lógica para obtener departamentos
    public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, List<DepartmentDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllDepartmentsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Departments
                .Select(d => new DepartmentDto(d.Id, d.Name))
                .ToListAsync(cancellationToken);
        }
    }
}