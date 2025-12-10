using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;
using TalentoPlus.Application.Interfaces;

namespace TalentoPlus.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendWelcomeEmailAsync(string recipientEmail, string recipientName)
        {
            var host = _config["SMTP_HOST"]!;
            var port = int.Parse(_config["SMTP_PORT"]!);
            var user = _config["SMTP_USER"]!;
            var password = _config["SMTP_PASSWORD"]!;
            
            try
            {
                using (var client = new SmtpClient(host, port))
                {
                    client.EnableSsl = true;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(user, password);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(user, "TalentoPlus RRHH"),
                        Subject = "¡Bienvenido a TalentoPlus!",
                        Body = $"Hola {recipientName},\n\nTu autoregistro ha sido exitoso. Pronto podrás autenticarte.",
                        IsBodyHtml = false,
                    };
                    mailMessage.To.Add(recipientEmail);

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores: Si falla el envío de correo (ej. credenciales inválidas), 
                // NO debería detener la aplicación. Se debe registrar el error.
                Console.WriteLine($"Error al enviar correo: {ex.Message}");
            }
        }
    }
}