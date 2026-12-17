using HoldMicroservice.Data;
using HoldMicroservice.MessageProducer;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using HoldMicroservice.Repositories;
using HoldMicroservice.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using NLog;
using NLog.Web;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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
//NLog
var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();
logger.Debug("start min service");

try
{
//RabbitMQ connection: Importerer værdier fra appsettings.json
    ConnectionSettings settings = ConnectionSettingsBuilder.Create()
        .Uri(new Uri(builder.Configuration["RabbitMQ:BrokerUri"]))
        .ContainerId("tutorial-send")
        .Build();

    IEnvironment environment = AmqpEnvironment.Create(settings);
    IConnection connection = await environment.CreateConnectionAsync();

//Bruger manager til at oprette en ny kø i RabbitMQ
    IManagement management = connection.Management();
    IQueueSpecification queue = management.Queue("HoldQueue").Type(QueueType.QUORUM);
    await queue.DeclareAsync();

    await management.Exchange("hold-events")
        .Type(ExchangeType.TOPIC)
        .DeclareAsync();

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

//Rabbit services
    builder.Services.AddSingleton(connection);
    builder.Services.AddSingleton<IRabbitMQProducer, RabbitMQProducer>();

//NLog services
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();


    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    
    // ---------- JWT Authentication ----------

// Henter JWT-indstillinger fra konfigurationen.
// I Docker leveres de via miljøvariabler fra Infrastructure.

    var jwtKey = builder.Configuration["JwtSettings:Key"]
                 ?? throw new InvalidOperationException(
                     "JwtSettings:Key mangler i konfigurationen.");

    if (jwtKey.Length < 32)
    {
        throw new InvalidOperationException(
            "JWT-nøglen skal være mindst 32 tegn.");
    }

    var jwtIssuer = builder.Configuration["JwtSettings:Issuer"]
                    ?? throw new InvalidOperationException(
                        "JwtSettings:Issuer mangler.");

    var jwtAudience = builder.Configuration["JwtSettings:Audience"]
                      ?? throw new InvalidOperationException(
                          "JwtSettings:Audience mangler.");

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            // Beholder IdentityMicroservices oprindelige claim-navne.
            options.MapInboundClaims = false;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                RoleClaimType = "role",
                NameClaimType = "name"
            };
        });

    builder.Services.AddAuthorization();
    
    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var database = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();

        var seeder = new DataSeeder(database);

        await seeder.SeedAsync();
    }

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    
    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
}
finally
{
    NLog.LogManager.Shutdown();
}