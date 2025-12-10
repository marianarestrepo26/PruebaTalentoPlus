// TalentoPlus/Extensions/ServiceCollectionExtensions.cs (CÓDIGO FINAL)

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using System.Threading.Tasks;
using System;
using MediatR;
using TalentoPlus.Application.Interfaces; 
using TalentoPlus.Domain.Entities;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.Infrastructure.Services; 

namespace TalentoPlus.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMonolithServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connString = configuration.GetConnectionString("DefaultConnection") ?? configuration["ConnectionStrings__DefaultConnection"];

            // 1. Configuración de DB, Contextos e Identity
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connString)); 
            
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
            
            services.AddIdentity<Employee, IdentityRole>(options => { /* ... */ })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            // 2. Servicios de Aplicación (MediatR y Servicios Externos)
            
            // REGISTRO DE MEDIATR: Usando el NOMBRE COMPLETO para evitar el error de 'using'
            services.AddMediatR(typeof(Program).Assembly);


            // Inyección de Dependencias
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPdfService, PdfService>();
            services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<IAiService, AiService>();

            return services;
        }

        // MÉTODO DE INICIALIZACIÓN ASÍNCRONO FINAL (que resuelve el error de DB)
        public static async Task InitializeDatabaseAsync(this IHost host) 
        {
            await Task.Delay(5000); // Dar un respiro a la DB (CRÍTICO)

            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;
            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>(); 
                await context.Database.EnsureCreatedAsync(); // CREA LAS TABLAS DE IDENTITY Y ESQUEMA
                
                var userManager = services.GetRequiredService<UserManager<Employee>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var config = services.GetRequiredService<IConfiguration>();

                if (!await roleManager.RoleExistsAsync("Admin")) 
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin")); 
                }

                // ... (Creación del Admin) ...
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DB INIT ERROR]: {ex.Message}");
            }
        }
    }
}