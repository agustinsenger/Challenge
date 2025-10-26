using Challenge.Application.Interfaces;
using Challenge.Infrastructure.Repositories;
using Challenge.Infrastructure.Services;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Challenge;

var builder = WebApplication.CreateBuilder(args);

// MVC / Controllers
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Challenge API",
        Version = "v1",
        Description = "API para gestionar productos"
    });

    // Incluir comentarios XML (generados por <GenerateDocumentationFile>true</GenerateDocumentationFile>)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

builder.Services.AddSingleton<IProductsService, ProductsService>();
builder.Services.AddSingleton<IProductRepository, ProductRepository>();

var app = builder.Build();

// Excepción global — debe registrarse al inicio del pipeline
app.UseCustomExceptionHandler(); // extensión definida arriba

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Challenge API v1");
        c.RoutePrefix = "swagger"; // /swagger
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
