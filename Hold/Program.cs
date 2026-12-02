using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using Hold.Repositories;

// Skal registreres FØR første kald til databasen.
// Fortæller driveren at Guid gemmes i det standardformat (UUID), så alle
// i gruppen (og andre sprog/værktøjer) læser de samme værdier.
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

// Repositoriet er stateless og bruger kun den thread-safe database -> Singleton er fint.
builder.Services.AddSingleton<IHoldRepository, HoldRepository>();

// Her tilføjes også dit servicelag, når det er klar, fx:
// builder.Services.AddScoped<IHoldService, HoldService>();

// --- Eksisterende opsætning ---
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