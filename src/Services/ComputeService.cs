using Rhino.Compute;

namespace RhinoComputeMCP.Services
{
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
}