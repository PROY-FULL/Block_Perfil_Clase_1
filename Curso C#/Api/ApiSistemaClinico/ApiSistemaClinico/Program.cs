using ApiSistemaClinico.Data;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Servicios;
using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var cadenaConexion = builder.Configuration.GetValue<string>("ConnectionStrings");

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });

});

builder.Services.AddScoped<IEspecialidades, ServicesEspecialidades>();
builder.Services.AddScoped<IDoctores, ServicesDoctores>();
builder.Services.AddScoped<IPacientes, ServicesPacientes>();
builder.Services.AddScoped<ICitas, CitasServices>();
builder.Services.AddScoped<IConsulta, ConsultaServices>();

builder.Services.AddScoped<ILogin, LoginServices>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IUsuarios, UsuariosServices>();



//Configurar la validacion del Token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) //"https://localhost/Citas/insertCitas,"Bearer":"sjdmisdfjsdjfsdfjdklsfjosdjfoidsujfojdsofjdsojfoisd"
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

        };
    });
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Mi API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();//Agregado
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.Run();
