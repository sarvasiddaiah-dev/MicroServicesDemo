using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

// CORS


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
           .AllowCredentials();
    });
});




builder.Services
    .AddReverseProxy()
    .LoadFromConfig(
        builder.Configuration.GetSection("ReverseProxy")
    );


var app = builder.Build();
app.UseHttpsRedirection();


// CORS Middleware


app.UseCors("AllowReactApp"); //UseCors aa rules ni actual ga incoming requests meeda apply chesthundi


// Gateway Test


app.MapGet("/", () =>
{
    return "API Gateway is running!";
});



// Reverse Proxy

app.MapReverseProxy(); 
//Incoming request URL ni (api/auth/... leda api/tms/...) appsettings.json lo unna routes tho match chesi, background lo respective microservice (7145 leda 7253) ki request pampi, akkadi response ni tirigi React ki isthundi.


app.Run();