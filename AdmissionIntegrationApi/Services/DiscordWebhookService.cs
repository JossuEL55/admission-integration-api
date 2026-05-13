using AdmissionIntegrationApi.Models;
using System.Net.Http.Json;

namespace AdmissionIntegrationApi.Services
{
    // Servicio para enviar notificaciones a Discord mediante webhooks
    public class DiscordWebhookService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public DiscordWebhookService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task SendAdmissionNotificationAsync(AdmissionRequest request)
        {
            var webhookUrl = _configuration["Discord:WebhookUrl"];

            var payload = new
            {
                content =
                    $"Nueva solicitud de admisión\n\n" +
                    $"Estudiante: {request.StudentName}\n" +
                    $"Representante: {request.RepresentativeName}\n" +
                    $"Correo: {request.Email}\n" +
                    $"Teléfono: {request.Phone}\n" +
                    $"Grado: {request.Grade}\n" +
                    $"Mensaje: {request.Message}"
            };

            await _httpClient.PostAsJsonAsync(webhookUrl, payload);
        }
    }
}