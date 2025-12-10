using Microsoft.EntityFrameworkCore;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Application.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Employee> Employees { get; set; }
        DbSet<Department> Departments { get; set; }
        DbSet<JobTitle> JobTitles { get; set; }
        DbSet<EducationLevel> EducationLevels { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
    
    
    // DTOs para PDF (simplificados, pueden estar en un DTOs/EmployeeDto.cs)
    
}