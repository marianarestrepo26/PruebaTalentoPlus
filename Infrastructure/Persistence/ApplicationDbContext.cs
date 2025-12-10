using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Application.Interfaces;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Persistence
{
    // Implementa IdentityDbContext para Employee y la interfaz de aplicación
    public class ApplicationDbContext : IdentityDbContext<Employee>, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        // DBSets requeridos por IApplicationDbContext
        public DbSet<Employee> Employees { get; set; } = default!;
        public DbSet<Department> Departments { get; set; } = default!;
        public DbSet<JobTitle> JobTitles { get; set; } = default!;
        public DbSet<EducationLevel> EducationLevels { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuraciones de mapeo a las tablas ya creadas con el script SQL
            builder.Entity<Employee>().ToTable("Employees"); 
            builder.Entity<Department>().ToTable("Departments");
            builder.Entity<JobTitle>().ToTable("JobTitles");
            builder.Entity<EducationLevel>().ToTable("EducationLevels");
            
            // Mapeo de Identity a PostgreSQL (convención de pluralización)
            builder.Entity<Employee>().ToTable("AspNetUsers"); 
            // Las tablas "Employees" y "AspNetUsers" ahora comparten la misma entidad Employee

            // Re-configuración de la relación de Empleados con sus catálogos
            builder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId);
            
            // ... (otras configuraciones de JobTitle y EducationLevel)
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => base.SaveChangesAsync(cancellationToken);
    }
}