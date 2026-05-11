namespace ProjectManagementApi.Services
{
    public class OrTools
    {
        private readonly HttpClient _httpClient;

        public OrTools(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> SolveAsync(object payload)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "http://127.0.0.1:8000/solve",
                payload
            );

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }
    }
}
    