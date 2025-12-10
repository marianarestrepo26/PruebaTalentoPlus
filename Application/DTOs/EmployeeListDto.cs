using System.ComponentModel.DataAnnotations;

namespace TalentoPlus.Application.DTOs
{
    public class EmployeeListDto
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string JobTitleName { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        private string PersonalEmail { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
    }
}