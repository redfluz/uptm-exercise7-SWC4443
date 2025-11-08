namespace frontend.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _http.BaseAddress = new Uri("http://localhost:5270/api/");
    }

    // Generic GET
    public async Task<List<T>?> GetListAsync<T>(string endpoint)
    {
        var uri = new Uri(_http.BaseAddress!, endpoint);
        var response = await _http.GetAsync(uri);
        if (!response.IsSuccessStatusCode)
        {
            // Log the status code and content for debugging
            var content = await response.Content.ReadAsStringAsync();
            throw new Exception($"API call failed with {response.StatusCode}: {content}");
        }

        var result = await response.Content.ReadFromJsonAsync<List<T>>();
        return result;
    }

    // Generic GET by ID
    public async Task<T?> GetAsync<T>(string endpoint, int id)
    {
        var url = $"{endpoint}/{id}";
        var response = await _http.GetAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            throw new Exception($"API call failed ({response.StatusCode}) for {url}: {content}");
            
        }

        var result = await response.Content.ReadFromJsonAsync<T>();
        return result;
    }

    // Generic POST
    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
    {
        var response = await _http.PostAsJsonAsync(endpoint, data);

        if (response.IsSuccessStatusCode) return await response.Content.ReadFromJsonAsync<TResponse>();
        var content = await response.Content.ReadAsStringAsync();
        throw new Exception($"POST failed ({response.StatusCode}) for {endpoint}: {content}");

    }

    // Generic PUT
    public async Task<TResponse?> PutAsync<TRequest, TResponse>(string endpoint, int id, TRequest data)
    {
        var url = $"{endpoint}/{id}";
        var response = await _http.PutAsJsonAsync(url, data);

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            throw new Exception($"PUT failed ({response.StatusCode}) for {url}: {content}");
        }

        // ✅ If no content (204 or empty body), just return default
        if (response.StatusCode == System.Net.HttpStatusCode.NoContent ||
            response.Content.Headers.ContentLength == 0)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<TResponse>();
    }


    // Generic DELETE
    public async Task DeleteAsync(string endpoint, int id)
    {
        var url = $"{endpoint}/{id}";
        var response = await _http.DeleteAsync(url);

        if (!response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            throw new Exception($"DELETE failed ({response.StatusCode}) for {url}: {content}");
        }
    }
}
