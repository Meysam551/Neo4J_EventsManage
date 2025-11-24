
using AMP.Domain.Contracts;
using AMP.Domain.Persistence;
using AMP.Intrustructure;
using MediatR;
using Microsoft.OpenApi.Models;
using Neo4j.Driver;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi();

// Registers all MediatR handlers in the specified assembly (here, your Application layer)
// This lets your app handle commands, queries, and notifications using MediatR
builder.Services.AddMediatR(typeof(AMP.Application.Events.CreateEventCommandHandler).Assembly);

// Register your repository 
builder.Services.AddScoped<IAmpEventRepository, AmpEventRepository>();


var uri = builder.Configuration["Neo4j:Uri"];
var user = builder.Configuration["Neo4j:User"];
var password = builder.Configuration["Neo4j:Password"];
var databaseName = builder.Configuration["Neo4j:Database"];

builder.Services.AddSingleton<IDriver>(_ =>
    GraphDatabase.Driver(uri, AuthTokens.Basic(user, password))
);

builder.Services.AddSingleton(new Neo4jInitializer(
    GraphDatabase.Driver(uri, AuthTokens.Basic(user, password)),
    databaseName
));



builder.Services.AddSwaggerGen(options =>
{
    // Add metadata
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AMP API",
        Version = "v1",
        Description = "API documentation for AMP DDD + CQRS project",
        Contact = new OpenApiContact
        {
            Name = "Meysam Ahgha Ahmadi",
            Email = "aghaahmadi551.m@gmail.com"
        }
    });

    // Include XML comments (optional but recommended)
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<Neo4jInitializer>();
    await initializer.InitializeAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "AMP API v1");
        options.RoutePrefix = string.Empty; // so it's available at root URL
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
