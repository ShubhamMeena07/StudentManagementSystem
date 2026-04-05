using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
using Serilog;
using StudentManagementSystem.Data;
using StudentManagementSystem.Middleware;
using StudentManagementSystem.Repositories.Implementations;
using StudentManagementSystem.Repositories.Interfaces;
using StudentManagementSystem.Services.Implementations;
using StudentManagementSystem.Services.Interfaces;
using System.Text;

// ═══════════════════════════════════════════════════
// SERILOG — must be configured before anything else
// ═══════════════════════════════════════════════════
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: "Logs/app-log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Replace default logger with Serilog
    builder.Host.UseSerilog();

    // ═══════════════════════════════════════════════
    // DATABASE
    // ═══════════════════════════════════════════════
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));

    // ═══════════════════════════════════════════════
    // DEPENDENCY INJECTION — Register your classes
    // ═══════════════════════════════════════════════
    builder.Services.AddScoped<IStudentRepository, StudentRepository>();
    builder.Services.AddScoped<IStudentService, StudentService>();
    builder.Services.AddScoped<IJwtService, JwtService>();

    builder.Services.AddControllers();

    // ═══════════════════════════════════════════════
    // JWT AUTHENTICATION
    // ═══════════════════════════════════════════════
    var jwtSection = builder.Configuration.GetSection("JwtSettings");
    var secretKey = jwtSection["SecretKey"]!;

    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSection["Issuer"],
                ValidAudience = jwtSection["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                                               Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

    builder.Services.AddAuthorization();

    // ═══════════════════════════════════════════════
    // SWAGGER — using Swashbuckle 6.9.0 + OpenApi 1.x
    // ═══════════════════════════════════════════════
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        // Basic API info shown at the top of Swagger UI
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Student Management System API",
            Version = "v1",
            Description = "Enterprise-level Student Management REST API"
        });

        // Tell Swagger: this API uses Bearer token authentication
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT token. Example: Bearer eyJhbGci..."
        });

        // Tell Swagger: apply that Bearer scheme to ALL endpoints
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id   = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // ═══════════════════════════════════════════════
    // BUILD THE APP
    // ═══════════════════════════════════════════════
    var app = builder.Build();

    // Global error handler — catches ALL unhandled exceptions
    // Must be registered FIRST in the pipeline
    app.UseMiddleware<GlobalExceptionMiddleware>();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Student Management API v1");
            options.RoutePrefix = string.Empty; // Swagger opens at https://localhost:XXXX/
        });
    }

    app.UseHttpsRedirection();

    // Authentication ("who are you?") must come before Authorization ("what can you do?")
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // Apply any pending EF Core migrations automatically on startup
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        Log.Information("Database migrations applied successfully.");
    }

    Log.Information("Student Management API is running.");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed to start. Check the error above.");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}