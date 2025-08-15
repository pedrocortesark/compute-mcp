using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using ModelContextProtocol.Server;
using RhinoComputeMCP.Services;
using RhinoComputeMCP.Tools;

var builder = Host.CreateEmptyApplicationBuilder(settings: null);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<ComputeTools>()
    .WithTools<MeshTools>();

builder.Services.AddHttpClient();
builder.Services.AddSingleton<IComputeService, ComputeService>();

await builder.Build().RunAsync();