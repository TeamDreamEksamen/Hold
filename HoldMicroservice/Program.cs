using HoldMicroservice.Data;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using HoldMicroservice.Repositories;
using HoldMicroservice.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


// Fortæller driveren at Guid gemmes i det standardformat 
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

// JWT Authentication
var jwtKey = builder.Configuration["JwtSettings:Key"]
             ?? throw new InvalidOperationException(
                 "JwtSettings:Key mangler");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT-nøglen skal være mindst 32 bytes");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "FitLife.Identity",

                ValidateAudience = true,
                ValidAudience = "FitLife",

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                RoleClaimType = "role",
                NameClaimType = "name"
            };
    });

builder.Services.AddAuthorization();

// Henter værdierne fra appsettings.json 
// "MongoDb:ConnectionString" svarer til sektionen "MongoDb" -> nøglen "ConnectionString".
var connectionString = builder.Configuration["MongoDb:ConnectionString"]
                       ?? throw new InvalidOperationException("MongoDb:ConnectionString mangler i konfigurationen");
var databaseName = builder.Configuration["MongoDb:DatabaseName"]
                   ?? throw new InvalidOperationException("MongoDb:DatabaseName mangler i konfigurationen");

// MongoClient er thread-safe og håndterer selv en connection pool,
// så der skal kun oprettes ÉN instans -> Singleton.
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));

// IMongoDatabase hentes fra klienten og injiceres i repositoriet.
builder.Services.AddSingleton<IMongoDatabase>(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(databaseName));


builder.Services.AddSingleton<IHoldRepository, HoldRepository>();
builder.Services.AddSingleton<IHoldService, HoldService>();


builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();

    var seeder = new DataSeeder(database);

    await seeder.SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();