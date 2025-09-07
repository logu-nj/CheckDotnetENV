
using CheckDotnetENV;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<Storage>(builder.Configuration.GetSection("Storage"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

foreach (var val in builder.Configuration.AsEnumerable())
{
    Console.WriteLine(val.Key+" = "+val.Value);
}

app.UseHttpsRedirection();

app.MapGet("/check", (IConfiguration config, IOptions<Storage> storage) =>
{
    System.Console.WriteLine(config["Storage:AWS"] + " " + storage.Value.Bucket);
    return config.AsEnumerable().ToDictionary();
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.Run();