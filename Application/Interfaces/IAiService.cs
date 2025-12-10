using TalentoPlus.Application.Interfaces;
using TalentoPlus.Application.DTOs; // Necesario para AiQueryInterpretation
using Microsoft.Extensions.Configuration; 

namespace TalentoPlus.Infrastructure.Services
{
    // IMPLEMENTA la interfaz de la capa Application
    public class AiService : IAiService
    {
        private readonly IConfiguration _config;
        
        public AiService(IConfiguration config)
        {
            _config = config;
            // Aquí se inicializa el cliente de Gemini usando _config["GEMINI_API_KEY"]
        }

        public Task<AiQueryInterpretation> InterpretQueryAsync(string naturalLanguageQuery)
        {
            // MOCK de la respuesta
            return Task.FromResult(new AiQueryInterpretation 
            {
                Entity = "Employee", 
                Action = "Count", 
                Filter = new Dictionary<string, string> { { "Question", naturalLanguageQuery } }
            });
        }
    }
    
    // Aquí también deberían ir las otras implementaciones: EmailService, PdfService, ExcelService.
}