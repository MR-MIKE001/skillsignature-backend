// Load .env (dev only — safe in prod if file doesn't exist)
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using skillSignature.Api.Middleware;
using skillSignature.Application.DTOs.Auth;
using skillSignature.Application.DTOs.Project;
using skillSignature.Application.Services;
using skillSignature.Application.Validators;
using skillSignature.Domain.Interfaces.Repositories;
using skillSignature.Domain.Interfaces.Services;
using skillSignature.Infrastructure.Repositories;
using skillSignature.Infrastructure.Services;
using skillSignature.Infrastructure.Data;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// ─── Database ──────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(maxRetryCount: 3)
    )
);

// ─── Repositories ──────────────────────────────────────────────────────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();

// ─── Infrastructure Services ────────────────────────────────────────────
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IBlobService, BlobService>();

// ─── Application Services ───────────────────────────────────────────────
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<AdminService>();


builder.Services.AddScoped<IValidator<SignUpRequestDto>, SignUpValidator>();
builder.Services.AddScoped<IValidator<LoginRequestDto>, LoginValidator>();
builder.Services.AddScoped<IValidator<CreateProjectRequestDto>, CreateProjectValidator>();
// ─── JWT Authentication ──────────────────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("Jwt:Secret is not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opts =>
    {
        opts.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                                           Encoding.UTF8.GetBytes(jwtSecret)),
            ClockSkew = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization();

// ─── Rate Limiting ──────────────────────────────────────────────────────
builder.Services.AddRateLimiter(opts =>
{
    opts.AddFixedWindowLimiter("login", o =>
    {
        o.PermitLimit = 10;
        o.Window = TimeSpan.FromMinutes(1);
        o.QueueLimit = 0;
    });
});

// ─── CORS ───────────────────────────────────────────────────────────────
builder.Services.AddCors(opts =>
    opts.AddPolicy("AllowAll", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod()
    )
);

// ─── Controllers ────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
        opts.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.CamelCase);

// ─── Swagger ────────────────────────────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "skillSignature API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT token",
    });

    // Use .Add() to avoid CS1922 collection initializer error
    var securityRequirement = new OpenApiSecurityRequirement();
    securityRequirement.Add(
        new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id = "Bearer"
            }
        },
        new List<string>()
    );
    c.AddSecurityRequirement(securityRequirement);
});

// ─── BUILD ──────────────────────────────────────────────────────────────
var app = builder.Build();

// ─── Middleware Pipeline (ORDER MATTERS) ────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();   // 1. Always first

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "skillSignature API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "skillSignature API";
        c.DisplayRequestDuration();
        c.EnablePersistAuthorization();
        c.DefaultModelsExpandDepth(-1);
    });
}

app.UseHttpsRedirection();    // 2. Force HTTPS
app.UseCors("AllowAll"); // 3. CORS before auth
app.UseRateLimiter();         // 4. Rate limiting
app.UseAuthentication();      // 5. Identify who the user is
app.UseAuthorization();       // 6. Decide what they can do
app.MapControllers();         // 7. Route to controllers

// ─── Auto-migrate on startup (dev only) ─────────────────────────────────
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    //await DbSeeder.SeedAsync(db);

}

app.Run();
