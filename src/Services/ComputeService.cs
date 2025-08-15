using Rhino.Compute;
using Rhino.Geometry;

namespace RhinoComputeMCP.Services
{
    public class ComputeService : IComputeService
    {

        private readonly HttpClient _httpClient;
        public ComputeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Mesh CreateFromBrep(Brep b)
        {
            var mesh = MeshCompute.CreateFromBrep(b);
            if (mesh == null)
                throw new Exception("Failed to create mesh from Brep.");
            return mesh[0];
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
}