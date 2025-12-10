using MediatR;
using TalentoPlus.Application.Interfaces;
using System.Text.Json;
using TalentoPlus.Infrastructure.Services;

namespace TalentoPlus.Application.Features.Dashboard.Queries
{
    // QUERY: Pide el resultado de una consulta en lenguaje natural
    public record GetAiQueryResultQuery(string NaturalLanguageQuery) : IRequest<string>;

    public class GetAiQueryResultQueryHandler : IRequestHandler<GetAiQueryResultQuery, string>
    {
        private readonly IAiService _aiService;
        // private readonly IApplicationDbContext _context; // Para la ejecución final del SQL/EF Core

        public GetAiQueryResultQueryHandler(IAiService aiService) //, IApplicationDbContext context)
        {
            _aiService = aiService;
            // _context = context;
        }

        public async Task<string> Handle(GetAiQueryResultQuery request, CancellationToken cancellationToken)
        {
            // 1. Interpretar la consulta con la IA (Gemini)
            // Aquí se simula la llamada a Gemini, que interpreta la pregunta en una estructura ejecutable.
            // var interpretation = await _aiService.InterpretQueryAsync(request.NaturalLanguageQuery);

            // SIMULACIÓN de interpretación (para que el código compile)
            var interpretation = new 
            {
                Entity = "Employee", 
                Action = "Count", 
                Filter = request.NaturalLanguageQuery.Contains("auxiliares") ? "JobTitle = Auxiliar" : "Department = Tecnologia"
            };

            // 2. Ejecutar la consulta interpretada en la DB (usando EF Core o SQL)
            // Aquí iría el código real para construir el EF Core Query (ej: _context.Employees.Where(...).CountAsync())
            
            // MOCK del resultado final
            if (interpretation.Action == "Count")
            {
                return $"El sistema encontró {new Random().Next(5, 30)} registros que cumplen la condición: '{interpretation.Filter}'";
            }
            
            return $"AI: Pregunta interpretada: '{request.NaturalLanguageQuery}'. (Se requiere implementación de ejecución de DB)";
        }
    }
}