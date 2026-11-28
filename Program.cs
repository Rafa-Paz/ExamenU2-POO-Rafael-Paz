using Microsoft.EntityFrameworkCore;
using CalculadoraRPN.Database;
using CalculadoraRPN.Services;
using CalculadoraRPN.Operators;
using CalculadoraRPN.Dtos;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();


builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

builder.Services.AddSingleton<IRpnService, RpnService>();


builder.Services.AddDbContext<CalculadoraDbContext>(
    options => options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "CalculadoraConnection"
        )
    )
);


builder.Services.AddScoped<IOperacionService, OperacionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();