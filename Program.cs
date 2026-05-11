using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProjectManagementApi.Data;
using ProjectManagementApi.Services;
using System.Text;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

var builder = WebApplication.CreateBuilder(args);

<<<<<<< HEAD
=======
//For CORS purposes 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

>>>>>>> a22e910 (Initial clean commit)
// ========================
// 🔐 Firebase Admin SDK
// ========================
// Uses GOOGLE_APPLICATION_CREDENTIALS env variable
var credentialPath = Path.Combine(
    AppContext.BaseDirectory,
    "Credentials",
    "firestore-key.json"
);

FirebaseApp.Create(new AppOptions
{
    Credential = GoogleCredential.FromFile(credentialPath)
});

// ========================
// Add services
// ========================

// SQL Server DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Firestore
builder.Services.AddSingleton<FirestoreService>();
<<<<<<< HEAD

=======
builder.Services.AddHttpClient<AiService>();
builder.Services.AddHttpClient<OrTools>(); 
>>>>>>> a22e910 (Initial clean commit)
// Controllers
builder.Services.AddControllers();

// ========================
// JWT Authentication
// ========================
var jwtKey = builder.Configuration["Jwt:Key"] ?? "ThisIsASecretKey123!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ProjectManagementApi";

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
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtIssuer,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        )
    };
});

// ========================
// Swagger / OpenAPI
// ========================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Project Management API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ========================
// Middleware pipeline
// ========================

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Project Management API v1");
    c.RoutePrefix = string.Empty;
});

<<<<<<< HEAD
app.UseHttpsRedirection();

=======
app.UseCors("AllowAngularDev");
app.UseHttpsRedirection();
>>>>>>> a22e910 (Initial clean commit)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
