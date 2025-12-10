using MediatR;
using TalentoPlus.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace TalentoPlus.Application.Features.Dashboard.Queries
{
    public record GetTotalEmployeesQuery() : IRequest<int>;

    public class GetTotalEmployeesQueryHandler : IRequestHandler<GetTotalEmployeesQuery, int>
    {
        private readonly IApplicationDbContext _context;

        public GetTotalEmployeesQueryHandler(IApplicationDbContext context) => _context = context;

        public async Task<int> Handle(GetTotalEmployeesQuery request, CancellationToken cancellationToken)
        {
            // Cuenta total de empleados activos
            return await _context.Employees.CountAsync(e => e.IsActive, cancellationToken);
        }
    }
}