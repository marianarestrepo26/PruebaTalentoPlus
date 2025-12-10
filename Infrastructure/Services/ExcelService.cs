using TalentoPlus.Application.Interfaces;
using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Infrastructure.Services
{
    public class ExcelService : IExcelService
    {
        public Task<List<EmployeeImportDto>> ImportEmployeesFromExcelAsync(Stream fileStream)
        {
            // LÓGICA CON EPPlus AQUÍ
            // MOCK: Retorna una lista vacía
            return Task.FromResult(new List<EmployeeImportDto>());
        }
    }
}