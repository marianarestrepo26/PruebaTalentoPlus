using Microsoft.AspNetCore.Mvc.RazorPages;
using MediatR;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Features.Employees.Queries;
using Microsoft.AspNetCore.Authorization;

namespace TalentoPlus.Pages.Employees
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IMediator _mediator;

        public IndexModel(IMediator mediator) => _mediator = mediator;

        public IList<EmployeeListDto> Employees { get; set; } = new List<EmployeeListDto>();

        public async Task OnGetAsync()
        {
            Employees = await _mediator.Send(new GetEmployeesListQuery());
        }
    }
}