using CA.ApplicationLayer;
using CA.InfrastructureLayer;
using CA.InfrastructureLayer.Extensions; 
using Infrastructure.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------------------
// --- 1. CONFIGURE SERVICES ---
// ------------------------------------------------------------------------

builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddApplicationServices();

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerWithJwt();


var app = builder.Build();

// ------------------------------------------------------------------------
// --- 2. CONFIGURE HTTP REQUEST PIPELINE (Middleware) ---
// ------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
    });
}

app.UseHttpsRedirection();

app.UseRouting();

app.MapControllers();

app.Run();