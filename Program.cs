// Program.cs (CÓDIGO FINAL Y FUNCIONAL)

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TalentoPlus.Extensions; // Para AddMonolithServices y InitializeDatabaseAsync
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ** 1. Configuración de Servicios (TODO CENTRALIZADO) **
builder.Services.AddMonolithServices(config); 

// ** 2. Configuración de JWT Authentication **
var jwtKey = config["JWT_KEY"] ?? "sA115zRW6UsFnSklUumfjJXmQ6mG3s";
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; 
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = config["JWT_ISSUER"],
        ValidAudience = config["JWT_AUDIENCE"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// ** 3. Configuración de Presentación y Autorización **
builder.Services.AddControllers().AddFluentValidation(cfg =>
{
    cfg.RegisterValidatorsFromAssemblyContaining<Program>(); 
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizePage("/Dashboard", "AdminPolicy"); 
    options.Conventions.AuthorizeFolder("/Employees", "AdminPolicy"); 
    options.Conventions.AllowAnonymousToPage("/Index");
    options.Conventions.AllowAnonymousToPage("/Login");
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login";
    options.LogoutPath = "/Logout"; 
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin")); 
});


var app = builder.Build();

// ** 4. Inicialización de DB (ASÍNCRONO) **
await app.InitializeDatabaseAsync(); 

// ** 5. Configuración de Pipeline **
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// app.UseHttpsRedirection(); 
app.UseStaticFiles(); 
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers(); 
app.MapRazorPages(); 

app.Run();