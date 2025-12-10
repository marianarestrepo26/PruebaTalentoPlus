using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalentoPlus.Application.DTOs;
using TalentoPlus.Application.Interfaces;


namespace TalentoPlus.Infrastructure.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateEmployeeCvPdf(EmployeeCvDto employeeData)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);

                    page.Header()
                        .Text("Hoja de Vida TalentoPlus S.A.S.")
                        .FontSize(16).Bold().AlignCenter();

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Spacing(10);

                        column.Item().Text("Datos Personales").FontSize(14).Bold().Underline();
                        column.Item().Text($"Nombre: {employeeData.FullName}");
                        column.Item().Text($"Email: {employeeData.PersonalEmail}");

                        column.Item().Text("Información Laboral").FontSize(14).Bold().Underline();
                        column.Item().Column(c =>
                        {
                            c.Item().Text($"Departamento: {employeeData.Department}");
                            c.Item().Text($"Cargo: {employeeData.JobTitle}");
                            c.Item().Text($"Salario: {employeeData.Salary}");
                            c.Item().Text($"Fecha Ingreso: {employeeData.HireDate}");
                        });

                        column.Item().Text("Perfil Profesional y Educación").FontSize(14).Bold().Underline();
                        column.Item().Text(employeeData.Profile);
                        column.Item().Text($"Nivel Educativo: {employeeData.EducationLevel}");
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Página ");
                        x.CurrentPageNumber();
                        x.Span(" de ");
                        x.TotalPages();
                    });
                });
            }).GeneratePdf();
        }
    }
}
