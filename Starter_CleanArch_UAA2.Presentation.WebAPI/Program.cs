using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Repositories;
using Starter_CleanArch_UAA2.ApplicationCore.Interfaces.Services;
using Starter_CleanArch_UAA2.ApplicationCore.Services;
using Starter_CleanArch_UAA2.Infrastructure.Database;
using Starter_CleanArch_UAA2.Infrastructure.Database.Repositories;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ajout des services et permet de relier les interfaces ou models pour que les instances soient créée
builder.Services.AddSingleton<Random>();
builder.Services.AddScoped<IExampleMessageService, ExampleMessageService>();
builder.Services.AddScoped<IInscriptionService, InscriptionService>();




//ajout des repos

builder.Services.AddScoped<IInscriptionRepository, InscriptionRepository>();

builder.Services.AddControllers();



builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));


});


builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
