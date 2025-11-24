using AMP.BlazorUI;
using AMP.BlazorUI.Components;
using AMP.BlazorUI.Services;
using AMP.Domain.Contracts;
using AMP.Intrustructure;
using AMP.Shared;
using Blazored.Toast;
using MediatR;
using Microsoft.Extensions.Options;
using Neo4j.Driver;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//builder.Services.AddHttpClient<OllamaClient>();

// Registers all MediatR handlers in the specified assembly (here, your Application layer)
// This lets your app handle commands, queries, and notifications using MediatR
builder.Services.AddMediatR(typeof(AMP.Application.Events.CreateEventCommandHandler).Assembly);

// Register your repository 
builder.Services.AddScoped<IUploadEventService, UploadEventService>();
builder.Services.AddScoped<IExecuteCypherQueryService, ExecuteCypherQueryService>();
builder.Services.AddScoped<IAmpEventRepository, AmpEventRepository>();

//Read Neo4j-related settings from appsettings.json and store them in DI as a strongly-typed object.
builder.Services.Configure<Neo4jOptions>(builder.Configuration.GetSection("Neo4j"));

builder.Services.AddSingleton<IDriver>(sp =>
{
    var options = sp.GetRequiredService<IOptions<Neo4jOptions>>().Value;
    return GraphDatabase.Driver(options.Uri, AuthTokens.Basic(options.User, options.Password));
});

builder.Services.AddScoped<IAmpEventRepository, AmpEventRepository>();


builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options => { options.DetailedErrors = true; });

builder.Services.AddBlazoredToast();

Log.Logger = new LoggerConfiguration()
    .WriteTo.File(
        "logs/log.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

var app = builder.Build();

var initializer = app.Services.GetRequiredService<Neo4jInitializer>();
await initializer.InitializeAsync();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
