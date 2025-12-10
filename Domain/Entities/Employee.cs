using Microsoft.AspNetCore.Identity;

namespace TalentoPlus.Domain.Entities;

public class Employee : IdentityUser
{
    // ID es heredado de IdentityUser (string)
    
    // Datos personales
    public string DocumentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PersonalEmail { get; set; } = string.Empty; // Email no-Identity
    public DateTime? DateOfBirth { get; set; }
    
    // Información Laboral
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
    public string ProfessionalProfile { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? ProfessionalEmail { get; set; } 

    // Relaciones (Claves Foráneas)
    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public int JobTitleId { get; set; }
    public JobTitle JobTitle { get; set; } = null!;

    public int EducationLevelId { get; set; }
    public EducationLevel EducationLevel { get; set; } = null!;
}