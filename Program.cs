using Microsoft.OpenApi.Models;
using GastoDiario.DB;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
     c.SwaggerDoc("v1", new OpenApiInfo { Title = "API Control de Gastos", Description = "API para controlar gastos", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI(c =>
   {
      c.SwaggerEndpoint("/swagger/v1/swagger.json", "API Control de Gastos V1");
   });
}

app.MapGet("/api/v1/gastos/{id}", (int id) => GastoDiarioDB.GetGasto(id));
app.MapGet("/api/v1/gastos", () => GastoDiarioDB.GetGastos());
app.MapPost("/api/v1/gastos", (Gastos gasto) => GastoDiarioDB.CreateGasto(gasto));
app.MapPut("/api/v1/gastos", (Gastos gasto) => GastoDiarioDB.UpdateGasto(gasto));
app.MapDelete("/api/v1/gastos/{id}", (int id) => GastoDiarioDB.RemoveGasto(id));

app.Run();