using Application.Interfaces;
using Application.Interfaces.External;
using Application.Servicios;
using Infra.ExternalServices.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.WriteIndented = true;

    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<IRestfulApi , RestfulApi>(restfulapi =>
{
    restfulapi.Timeout = TimeSpan.FromSeconds(30);

});

builder.Services.AddHttpClient<IRandomUser, RandomUser>(user =>
{
    user.Timeout = TimeSpan.FromSeconds(30);

});

builder.Services.AddHttpClient<IWebHook, WebHook>(user =>
{
    user.Timeout = TimeSpan.FromSeconds(30);

});

builder.Services.AddScoped<IRestfulApi, RestfulApi>();
builder.Services.AddScoped<IRandomUser, RandomUser>(); 
builder.Services.AddScoped<IWebHook, WebHook>();
builder.Services.AddScoped<IRestfulApiService, RestfulApiService>();
builder.Services.AddScoped<IRandomUserService, RandomUserService>();
builder.Services.AddScoped<IWebHookService, WebHookService>();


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
