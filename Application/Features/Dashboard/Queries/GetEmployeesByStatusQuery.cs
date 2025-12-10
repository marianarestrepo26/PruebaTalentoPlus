using MediatR;
using TalentoPlus.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TalentoPlus.Application.Features.Dashboard.Queries
{
    public record GetEmployeesByStatusQuery(string Status) : IRequest<int>;

    public class GetEmployeesByStatusQueryHandler : IRequestHandler<GetEmployeesByStatusQuery, int>
    {
        private readonly IApplicationDbContext _context;

        public GetEmployeesByStatusQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<int> Handle(GetEmployeesByStatusQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Employees.AsQueryable();

            if (request.Status.Equals("Vacation", StringComparison.OrdinalIgnoreCase))
            {
                // Asumiendo que Inactivo/Vacaciones es !IsActive
                query = query.Where(e => !e.IsActive);
            }
            else if (request.Status.Equals("Tech", StringComparison.OrdinalIgnoreCase))
            {
                // Filtro por departamento (JOIN implícito)
                query = query.Include(e => e.Department).Where(e => e.Department.Name == "Tecnología");
            }
            
            return await query.CountAsync(cancellationToken);
        }
    }
}