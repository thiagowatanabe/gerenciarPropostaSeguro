using Microsoft.EntityFrameworkCore;
using ContratacaoService.Application.UseCases;
using ContratacaoService.Application.Interfaces;
using ContratacaoService.Domain.Interfaces.Repositories;
using ContratacaoService.Infrastructure.Data;
using ContratacaoService.Infrastructure.Repositories;
using ContratacaoService.Infrastructure.Clients;

var builder = WebApplication.CreateBuilder(args);

// banco
var cs = builder.Configuration.GetConnectionString("Postgres");
builder.Services.AddDbContext<ContratacaoDbContext>(o => o.UseNpgsql(cs));

// DI
builder.Services.AddScoped<IContratacaoRepository, ContratacaoRepository>();
builder.Services.AddScoped<ContratarProposta>();

// HttpClient p/ chamar PropostaService
builder.Services.AddHttpClient<IPropostaClient, PropostaClient>(client =>
{
    // ajuste a URL conforme onde o PropostaService está rodando
    client.BaseAddress = new Uri("http://localhost:5080");
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

// Executa migrations automaticamente ao iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ContratacaoDbContext>();
    db.Database.Migrate();
}

app.MapControllers();
app.Run();