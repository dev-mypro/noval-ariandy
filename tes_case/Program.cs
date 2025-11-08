using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using tes_case.Data;
using tes_case.Repositories;
using tes_case.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration defaults (can be overridden with environment variables)
builder.Configuration.AddEnvironmentVariables();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Memory cache
builder.Services.AddMemoryCache();

// Database: MySQL via Pomelo (use env var ConnectionStrings__DefaultConnection or set in appsettings)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? builder.Configuration["DEFAULT_CONNECTION"]
                       ?? builder.Configuration["ConnectionStrings:DefaultConnection"]
                       ?? builder.Configuration["CONNECTIONSTRING"]
                       ?? "Server=db;Port=3306;Database=testdb;User=appuser;Password=secret;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Repositories & services
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

// JWT Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = builder.Configuration["JWT_KEY"] 
    ?? builder.Configuration["Jwt:Key"] 
    ?? throw new InvalidOperationException("JWT_KEY environment variable is required! Set it in .env or environment variables.");
var issuer = jwtSection["Issuer"] ?? "tes_case";
var audience = jwtSection["Audience"] ?? "tes_case_clients";
byte[] jwtKeyBytes;
try
{
    jwtKeyBytes = Convert.FromBase64String(jwtKey);
}
catch
{
    jwtKeyBytes = Encoding.UTF8.GetBytes(jwtKey);
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(jwtKeyBytes)
        };
    });

builder.Services.AddAuthorization();

// Serve static pages from 'page' folder
builder.Services.AddDirectoryBrowser();

var app = builder.Build();

// Configure static files to use 'page' folder
var pageFolder = Path.Combine(app.Environment.ContentRootPath, "page");
var pageFileOptions = new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(pageFolder),
    RequestPath = ""
};
app.UseStaticFiles(pageFileOptions);

// Run migrations with retry for DB cold-start
MigrationHelper.MigrateDatabaseWithRetry(app.Services);

// Check for --seed flag to seed database
if (args.Contains("--seed"))
{
    await DbSeeder.SeedAsync(app.Services, 4);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Default file
app.MapGet("/", context =>
{
    context.Response.Redirect("/home.html");
    return Task.CompletedTask;
});

app.Run();
