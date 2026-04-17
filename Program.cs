using BackProyectoIntegrador.Data;
using BackProyectoIntegrador.Service.Impl;
using BackProyectoIntegrador.Service.Serv;
using DinkToPdf;
using DinkToPdf.Contracts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IPdfService, PdfServiceImpl>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ConexionDB>();
builder.Services.AddScoped<IUsuario, UsuarioImpl>();
builder.Services.AddScoped<IEvaluacionService, EvaluacionServiceImpl>();
builder.Services.AddScoped<IMarketingService, MarketingServiceImpl>();
var app = builder.Build();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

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
