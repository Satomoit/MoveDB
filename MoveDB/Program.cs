using MoveDB.Aplicacao;
using MoveDB.Infra.Repositorios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Os dados ficam em memória: o repositório precisa ser único para a aplicação inteira,
// senão cada requisição recebe uma lista vazia nova.
builder.Services.AddSingleton<FilmeRepositorio>();
builder.Services.AddScoped<FilmeService>();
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
