using Microsoft.EntityFrameworkCore;
using Proposta.Adapters.Controllers;
using Proposta.Application.Interfaces.UseCases;
using Proposta.Application.UseCases;
using Proposta.Domain.Interfaces.Repositories;
using Proposta.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Serviços
builder.Services.AddControllers()
    .AddApplicationPart(typeof(PropostaController).Assembly);

// Configuração de injeção de dependências
builder.Services.AddTransient<ICriarPropostaUseCase, CriarPropostaUseCase>();
builder.Services.AddTransient<IListarPropostasUseCase, ListarPropostasUseCase>();
builder.Services.AddTransient<IAlterarStatusPropostaUseCase, AlterarStatusPropostaUseCase>();
builder.Services.AddTransient<IPropostaRepository, PropostaRepository>();

builder.Services.AddDbContext<PropostaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Proposta API v1");
        c.RoutePrefix = string.Empty; // Isso faz o Swagger abrir direto em http://localhost:5000
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Rota base opcional para teste rápido
app.MapGet("/", () => "API Proposta rodando!");

app.Run();