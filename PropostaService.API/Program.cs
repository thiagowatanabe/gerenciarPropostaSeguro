using Microsoft.EntityFrameworkCore;
using PropostaService.Application.UseCases;
using PropostaService.Domain.Interfaces.Repositories;
using PropostaService.Infrastructure.Data;
using PropostaService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// EF Core + Postgres
var cs = builder.Configuration.GetConnectionString("Postgres");
builder.Services.AddDbContext<PropostaDbContext>(o => o.UseNpgsql(cs));

// DI (Ports & Adapters + UseCases)
builder.Services.AddScoped<IPropostaRepository, PropostaRepository>();
builder.Services.AddScoped<CriarProposta>();
builder.Services.AddScoped<ListarPropostas>();
builder.Services.AddScoped<ObterProposta>();
builder.Services.AddScoped<AlterarStatusProposta>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

// Executa migrations automaticamente ao iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PropostaDbContext>();
    db.Database.Migrate();
}

app.MapControllers();

app.Run();
