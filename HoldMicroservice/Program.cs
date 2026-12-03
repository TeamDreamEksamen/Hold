using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using HoldMicroservice.Repositories;


// Fortæller driveren at Guid gemmes i det standardformat 
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);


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


builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();