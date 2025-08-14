
# compute-mcp: Workshop & Running Guide

This guide will walk you through setting up, running, and testing the compute-mcp Model Context Protocol (MCP) server, including integration with Rhino Compute and the MCP Inspector.

---

## Prerequisites

- [.NET 8.0 SDK or later](https://dotnet.microsoft.com/download)
- Node.js (for MCP Inspector): https://nodejs.org/
- (Optional) Rhino Compute server running locally or remotely

---

## 1. Project Setup

Clone or create your project, then initialize a new .NET console app:

```powershell
dotnet new console -n RhinoComputeMCP
cd RhinoComputeMCP
```

---

## 2. Add Required NuGet Packages

Install the following packages:

```powershell
dotnet add package Microsoft.Extensions.Hosting --version 9.0.6
dotnet add package Microsoft.Extensions.Http --version 9.0.8
dotnet add package ModelContextProtocol --version 0.3.0-preview.1
dotnet add package Newtonsoft.Json --version 13.0.3
dotnet add package Rhino3dm --version 8.17.0
dotnet add package System.Text.Json --version 9.0.6
```

---

## 3. Project Structure

Your project should have the following structure:

```
src/
  Program.cs
  Services/
	IComputeService.cs
	ComputeService.cs
  Shared/
	RhinoCompute.cs
  Tools/
	ComputeTools.cs
```

---

## 4. Implement the MCP Server

Update `Program.cs`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using RhinoComputeMCP.Services;
using RhinoComputeMCP.Tools;

var builder = Host.CreateEmptyApplicationBuilder(settings: null);

builder.Services
	.AddMcpServer()
	.WithStdioServerTransport()
	.WithTools<ComputeTools>();

builder.Services.AddHttpClient<IComputeService, ComputeService>();

await builder.Build().RunAsync();
```

---

## 5. Implement the Compute Service

`src/Services/IComputeService.cs`:
```csharp
public interface IComputeService
{
	Task<string> GetVersionAsync();
}
```

`src/Services/ComputeService.cs`:
```csharp
using Rhino.Compute;

public class ComputeService : IComputeService
{
	private readonly HttpClient _httpClient;
	public ComputeService(HttpClient httpClient)
	{
		_httpClient = httpClient;
	}

	public async Task<string> GetVersionAsync()
	{
		var response = await _httpClient.GetAsync($"{ComputeServer.WebAddress}/version");
		if (response.IsSuccessStatusCode)
			return await response.Content.ReadAsStringAsync();
		else
			throw new HttpRequestException($"Error fetching from Rhino.Compute: {response.StatusCode}");
	}
}
```

---

## 6. Implement the MCP Tool

`src/Tools/ComputeTools.cs`:
```csharp
using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using RhinoComputeMCP.Services;

[McpServerToolType]
public class ComputeTools
{
	private readonly IComputeService computeService;

	public ComputeTools(IComputeService computeService)
	{
		this.computeService = computeService;
	}

	[McpServerTool, Description("Get the version of the compute service")]
	public async Task<string> GetVersionAsync()
	{
		var version = await computeService.GetVersionAsync();
		return JsonSerializer.Serialize(version);
	}
}
```

---

## 7. Rhino Compute Integration

`src/Shared/RhinoCompute.cs` provides static methods to communicate with a Rhino Compute server. Set the `WebAddress`, `AuthToken`, or `ApiKey` as needed. Example:

```csharp
Rhino.Compute.ComputeServer.WebAddress = "http://localhost:6500";
var result = Rhino.Compute.ComputeServer.Post<ReturnType>("/functionName", arg1, arg2);
```

---

## 8. Configure MCP Inspector

Install the MCP Inspector globally:

```powershell
npm install -g @modelcontextprotocol/inspector
```

Update `.vscode/mcp.json`:

```jsonc
{
	"inputs": [],
	"servers": {
		"rhinoComputeMcp": {
			"type": "stdio",
			"command": "dotnet",
			"args": [
				"run",
				"--project",
				"PATH_TO_YOUR_PROJECT\\RhinoComputeMCP.csproj"
			],
			"env": {}
		}
	}
}
```

Replace `PATH_TO_YOUR_PROJECT` with the correct path to your project.

---

## 9. Running and Testing

To run the MCP server:

```powershell
dotnet run --project src/RhinoComputeMCP.csproj
```

To test with the MCP Inspector:

```powershell
npx @modelcontextprotocol/inspector dotnet run
```

---

## 10. Troubleshooting

- Ensure all NuGet packages are installed and restored.
- If you see errors about `AddHttpClient`, make sure `Microsoft.Extensions.Http` is installed.
- If `GetVersion` fails, check that your Rhino Compute server is running and accessible.
- Review exception messages for more details.

---

## 11. References

- [Model Context Protocol](https://github.com/microsoft/model-context-protocol)
- [lets-learn-mcp-csharp](https://github.com/microsoft/lets-learn-mcp-csharp)
