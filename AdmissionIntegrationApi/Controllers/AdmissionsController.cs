using AdmissionIntegrationApi.Models;
using AdmissionIntegrationApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace AdmissionIntegrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdmissionsController : ControllerBase
    {
        // Inyección de dependencias para los servicios de Google Sheets y Discord Webhook
        private readonly GoogleSheetsService _googleSheetsService;
        private readonly DiscordWebhookService _discordWebhookService;

        public AdmissionsController(GoogleSheetsService googleSheetsService, DiscordWebhookService discordWebhookService)
        {
            _googleSheetsService = googleSheetsService;
            _discordWebhookService = discordWebhookService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAdmission([FromBody] AdmissionRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _googleSheetsService.AddAdmissionAsync(request);
            await _discordWebhookService.SendAdmissionNotificationAsync(request);

            var response = new
            {
                message = "Solicitud de admisión registrada correctamente en Google Sheets.",
                data = request
            };

            return Ok(response);
        }
    }
}