using AdmissionIntegrationApi.Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;

namespace AdmissionIntegrationApi.Services
{
    //Servicio para interactuar con Google Sheets. Este servicio se encarga de agregar
    //una nueva fila a una hoja de cálculo d Google Sheets cada vez que se recibe una
    //solicitud de admisión.
    public class GoogleSheetsService
    {
        private readonly IConfiguration _configuration;

        public GoogleSheetsService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task AddAdmissionAsync(AdmissionRequest request)
        {
            var spreadsheetId = _configuration["GoogleSheets:SpreadsheetId"];
            var sheetName = _configuration["GoogleSheets:SheetName"];
            var credentialsPath = _configuration["GoogleSheets:CredentialsPath"];

            GoogleCredential credential;

            using (var stream = new FileStream(credentialsPath!, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(SheetsService.Scope.Spreadsheets);
            }

            var service = new SheetsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "AdmissionIntegrationApi"
            });

            var values = new List<IList<object>>
            {
                new List<object>
                {
                    Guid.NewGuid().ToString(),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    request.StudentName,
                    request.RepresentativeName,
                    request.Email,
                    request.Phone,
                    request.Grade,
                    request.Message
                }
            };

            var valueRange = new ValueRange
            {
                Values = values
            };

            var range = $"{sheetName}!A:H";

            var appendRequest = service.Spreadsheets.Values.Append(
                valueRange,
                spreadsheetId,
                range
            );

            appendRequest.ValueInputOption =
                SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;

            await appendRequest.ExecuteAsync();
        }
    }
}