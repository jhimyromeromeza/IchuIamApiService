using IamServiceApi.IAM.Application.Internal.CommandServices;
using IamServiceApi.IAM.Application.Internal.OutboundServices;
using IamServiceApi.IAM.Application.Internal.Queries;
using IamServiceApi.IAM.Domain.Repositories;
using IamServiceApi.IAM.Domain.Services;
using IamServiceApi.IAM.Domain.Services.Queries;
using IamServiceApi.IAM.Infrastructure.Hashing.BCrypt.Services;
using IamServiceApi.IAM.Infrastructure.Messaging.RabbitMQ;
using IamServiceApi.IAM.Infrastructure.Persistence.EFC.Repositories;
using IamServiceApi.IAM.Infrastructure.Pipeline.Middleware.Components;
using IamServiceApi.IAM.Infrastructure.Tokens.JWT.Configuration;
using IamServiceApi.IAM.Infrastructure.Tokens.JWT.Services;
using IamServiceApi.Shared.Domain.Repositories;
using IamServiceApi.Shared.Infrastructure.Persistence.EFC.Configuration;
using IamServiceApi.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Service Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

//Register RabbitMQ Publisher
builder.Services.AddSingleton<RabbitMqPublisher>();
// TokenSettings Configuration

builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

// Service User
builder.Services.AddScoped<IUserCommandService, UserCommandService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IHashingService, HashingService>();
builder.Services.AddScoped<IUserQueryService, UserQueryService>();

builder.Services.AddHttpContextAccessor();


// Add Databases Services
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    }
    else if (builder.Environment.IsProduction())
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            .LogTo(Console.WriteLine, LogLevel.Error);
        
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


var app = builder.Build();

// Verify if the database exists and create it if it doesn't
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    context.Database.Migrate();
}

// Swagger en todos los entornos
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "IAM API v1");
    options.RoutePrefix = "swagger";
});

app.MapOpenApi();

app.UseCors("AngularPolicy");

app.UseHttpsRedirection();
//app.UseMiddleware<RequestAuthorizationMiddleware>();
app.MapControllers();

app.Run();