using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using RhinoComputeMCP.Services;

namespace RhinoComputeMCP.Tools
{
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
}