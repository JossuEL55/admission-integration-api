using AdmissionIntegrationApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//Agregar el servicio de Google Sheets para que pueda ser inyectado en los controladores
builder.Services.AddScoped<GoogleSheetsService>();

//Agregar el servicio de Discord Webhook para que pueda ser inyectado en los controladores
builder.Services.AddHttpClient<DiscordWebhookService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
