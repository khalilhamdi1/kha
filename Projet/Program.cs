using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Projet;
using Projet.Data;
using Projet.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// --- 1. Add services to the container ---

// Get the connection string once to reuse it
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

#region Database Contexts
// Register ALL your DbContexts using the same connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<expertJuridiqueDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<DemandeDbContext>(options =>
    options.UseSqlServer(connectionString));
#endregion

#region Repositories
// Register all your repositories
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<ProduitRepository>();
builder.Services.AddScoped<InvestissementRepository>();
builder.Services.AddScoped<expertJuridiqueRepository>();
builder.Services.AddScoped<DemandeRepository>();
#endregion

#region Other Services
// Add AutoMapper for object mapping
builder.Services.AddAutoMapper(typeof(MappingConfig));

// Add other core services
builder.Services.AddControllers();
builder.Services.AddHttpClient();
#endregion

#region CORS Configuration
// This allows your Angular front-end to communicate with the API
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Angular default port
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});
#endregion

#region JWT Authentication
// This sets up the security scheme to validate JWT tokens
builder.Services.AddAuthentication(options =>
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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});
#endregion

#region Swagger Configuration
// This configures Swagger to generate API documentation and provide a UI for testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Projet API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\""
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});
#endregion

// --- 2. Build the application ---
var app = builder.Build();

// --- 3. Configure the HTTP request pipeline ---

// Seed the database with a default admin if none exists
SeedData.Initialize(app);

// Configure middleware for development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
// Apply the CORS policy. This must come before UseAuthentication and UseAuthorization
app.UseCors(MyAllowSpecificOrigins);

// IMPORTANT: These two must be in this order
app.UseAuthentication();
app.UseAuthorization();

// This maps the controller routes
app.MapControllers();

app.Run();