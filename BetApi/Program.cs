using BetApi.Data;
using Microsoft.EntityFrameworkCore;
using BetApi.Services.Dev;
using BetApi.Services.Pro;
using BetApi.Services.Teams;
using BetApi.Services.ProType;
using BetApi.Services.Roles;
using BetApi.Services.Auth;
using Microsoft.OpenApi;
using BetApi.Models.Config;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddOpenApi();

//Add swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen( options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Developer API",
        Description = "An ASP.NET Core Web API for managing developers, projects, teams, and roles.",
        
    });
    var xmlFilename = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    options.IncludeXmlComments(xmlPath);

    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Paste your JWT token here. Do not include the word 'Bearer'.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(openApiDocument =>
    {
        // Create a reference to the previously defined "bearer" scheme
        var bearerSchemeReference =
            new OpenApiSecuritySchemeReference("bearer", openApiDocument);

        // Create a container for security requirements
        var securityRequirement = new OpenApiSecurityRequirement();

        // JWT bearer auth does not use scopes here, so the list is empty
        securityRequirement[bearerSchemeReference] = new List<string>();

        return securityRequirement;
    });
});

//JWT
var jwtSettings = new JwtSetting();
builder.Configuration.Bind("JwtSettings", jwtSettings);
builder.Services.AddSingleton(jwtSettings);

builder.Services
    .AddAuthentication(options =>
    {
        // Use JWT bearer tokens when trying to identify the user
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

        // Use JWT bearer tokens when access is denied and a challenge is needed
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
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
            )
        };
    });

// Add DbContext
builder.Services.AddDbContext<DevDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Add services
builder.Services.AddScoped<IDeveloperService, DeveloperService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IProTypeService, ProTypeService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
