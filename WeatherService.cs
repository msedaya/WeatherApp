using System.Text.Json;
using System.Text.Json.Serialization;

public class WeatherService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
          
    };

    public WeatherService(string apiKey)
    {
        _apiKey = apiKey;
        _http = new HttpClient();
    }

    public async Task<WeatherResponse?> GetWeatherAsync(string city)
    {
        try
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";

            string json = await _http.GetStringAsync(url);

            return JsonSerializer.Deserialize<WeatherResponse>(json, _jsonOptions);
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("City not found or network error.");
            return null;
        }
    }

    public async Task<List<WeatherResponse>> GetMultipleCitiesAsync(List<string> cities)
{
    // Start ALL requests at the same time
    List<Task<WeatherResponse?>> tasks = cities
        .Select(city => GetWeatherAsync(city))
        .ToList();

    // Wait for ALL of them to finish
    WeatherResponse?[] results = await Task.WhenAll(tasks);

    // Filter out any nulls (failed requests)
    return results.Where(r => r != null).Select(r => r!).ToList();
}
}