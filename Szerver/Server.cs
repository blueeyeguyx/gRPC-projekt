using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CarGrpc;
using MySqlConnector;
using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Configuration;
using Kliens_Szerver_App.Services;
using Kliens_Szerver_App;
using Microsoft.AspNetCore.Hosting;

var builder = WebApplication.CreateBuilder(args); 
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000, o =>
    {
        o.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http2;
    });
});

builder.Services.AddGrpc();
Globals.connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var app = builder.Build();

app.MapGrpcService<CarService>();
app.MapGrpcService<UserService>();
app.MapGet("/", () => "gRPC server running.");
app.Run();