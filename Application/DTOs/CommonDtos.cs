namespace TalentoPlus.Application.DTOs
{
    // DTO para el PDF (Usado por IPdfService)
    public record EmployeeCvDto(
        string FullName, 
        string Document, 
        string JobTitle, 
        string Department, 
        string Profile,
        string PersonalEmail,
        string Salary,
        string HireDate,
        string EducationLevel
    );

    // DTO para la importación de Excel (Usado por IExcelService)
    public record EmployeeImportDto(
        string DocumentNumber,
        string FirstName,
        string LastName,
        string PersonalEmail,
        string JobTitleName,
        string DepartmentName
        // ... otros campos del Excel
    );

    // Clase para la interpretación de la IA (Usado por IAiService)
    public class AiQueryInterpretation
    {
        public string Entity { get; set; } = string.Empty; // Ej: "Employee"
        public string Action { get; set; } = string.Empty; // Ej: "Count"
        public Dictionary<string, string> Filter { get; set; } = new(); // Ej: { "JobTitle": "Auxiliar" }
    }
}