using ProcessamentoDeAmostras.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersApi();
builder.Services.AddCorsApi();
builder.Services.AddInfraestruturaAnalise();
builder.Services.AddServices(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
