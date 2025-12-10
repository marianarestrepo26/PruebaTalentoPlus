using TalentoPlus.Application.DTOs;

namespace TalentoPlus.Application.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string recipientEmail, string recipientName);
}

public interface IExcelService
{
    Task<List<EmployeeImportDto>> ImportEmployeesFromExcelAsync(Stream fileStream);
}

public interface IAiService
{
    // Devuelve una estructura que el sistema pueda interpretar
    Task<AiQueryInterpretation> InterpretQueryAsync(string naturalLanguageQuery);
}