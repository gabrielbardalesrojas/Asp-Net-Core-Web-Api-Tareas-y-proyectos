using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TareaAPI.Data;
using TareaAPI.Models;
using System.Text;
using TareaAPI.Services; 
using Microsoft.AspNetCore.Mvc; 
using System.Net.Mime; 


var builder = WebApplication.CreateBuilder(args);

// 1.  Conexión a MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// 2. Configuración JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]!);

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
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

// 3. Configuración de Políticas de Autorización
builder.Services.AddAuthorization(options =>
{
    
    options.AddPolicy("SoloAdmin", policy => policy.RequireRole(Usuario.AdminProyecto)); 
    options.AddPolicy("DesarrolladorAcceso", policy => policy.RequireRole(Usuario.AdminProyecto, Usuario.Desarrollador));
});

// 4. Servicios
builder.Services.AddScoped<IJwtService, JwtService>();


builder.Services.AddControllers(options =>
{
    options.SuppressAsyncSuffixInActionNames = false;

})
.AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
});



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => 
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "TareaAPI", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando el esquema Bearer. Ejemplo: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});
// =======================================================
// NUEVA CONFIGURACIÓN: CORS (para que el Front-end funcione)
// =======================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy",
        policy =>
        {
            policy.AllowAnyOrigin() // Permite cualquier origen (para desarrollo)
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});
const string MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var app = builder.Build();


// =======================================================
// APLICAR CORS
// =======================================================
app.UseCors("CorsPolicy"); // <-- Aplicar aquí, antes de UseAuthentication/UseAuthorization
// =======================================================


    app.UseSwagger();
    app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


