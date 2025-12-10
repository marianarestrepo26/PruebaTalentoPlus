using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using TalentoPlus.Application.Features.Dashboard.Queries;

namespace TalentoPlus.Pages // <--- NAMESPACE CORRECTO
{
    // [Authorize(Roles = "Admin")] // Descomentar al tener el login/seed funcionando
    public class DashboardModel : PageModel
    {
        private readonly IMediator _mediator;

        public DashboardModel(IMediator mediator)
        {
            _mediator = mediator;
        }

        // Propiedades para las tarjetas del Dashboard (TODAS INTS O STRINGS SIMPLES)
        public int TotalEmployees { get; set; }
        public int EmployeesOnVacation { get; set; }
        public int EmployeesInTech { get; set; } 
        public string QueryResult { get; set; } = "Resultado de la consulta IA aparecerá aquí.";
        
        [BindProperty] 
        public string AiQueryText { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            // Cargar datos de las tarjetas
            TotalEmployees = await _mediator.Send(new GetTotalEmployeesQuery());
            
            // Llama a las Queries de la capa de Application
            EmployeesOnVacation = await _mediator.Send(new GetEmployeesByStatusQuery("Vacation"));
            EmployeesInTech = await _mediator.Send(new GetEmployeesByStatusQuery("Tech"));
        }

        public async Task<IActionResult> OnPostAiQueryAsync()
        {
            if (string.IsNullOrWhiteSpace(AiQueryText))
            {
                QueryResult = "Por favor, ingresa una pregunta.";
                await OnGetAsync();
                return Page();
            }

            var query = new GetAiQueryResultQuery(AiQueryText);
            QueryResult = await _mediator.Send(query);

            await OnGetAsync(); 
            return Page();
        }
    }
}