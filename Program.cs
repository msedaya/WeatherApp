Console.WriteLine("\n====== Weather App ======\n");

Console.Write("Enter your OpenWeatherMap API key: ");
string apiKey = Console.ReadLine() ?? "";

WeatherService service = new WeatherService(apiKey);
bool running = true;

while (running)
{
    Console.WriteLine("\n1. Check one city");
    Console.WriteLine("2. Check multiple cities");
    Console.WriteLine("3. Exit");
    Console.Write("\nChoose: ");
    string choice = Console.ReadLine() ?? "0";

    switch (choice)
    {
        case "1":
            Console.Write("Enter city name: ");
            string city = Console.ReadLine() ?? "";
            Console.WriteLine("Fetching weather...\n");
            WeatherResponse? result = await service.GetWeatherAsync(city);
            if (result != null) PrintWeather(result);
            break;

        case "2":
            Console.Write("Enter cities separated by commas (e.g. Manila,Tokyo,London): ");
            string input = Console.ReadLine() ?? "";
            List<string> cities = input.Split(',')
                                       .Select(c => c.Trim())
                                       .ToList();
            Console.WriteLine("Fetching weather for all cities...\n");
            List<WeatherResponse> results = await service.GetMultipleCitiesAsync(cities);
            foreach (var r in results) PrintWeather(r);
            break;

        case "3":
            Console.WriteLine("Goodbye!");
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }

   void PrintWeather(WeatherResponse r)
{
    Console.WriteLine($"📍 {r.Name}, {r.Sys.Country}");
    Console.WriteLine($"🌤️  {r.Weather[0].Description}");
    Console.WriteLine($"🌡️  {r.Main.Temp:F1}°C (feels like {r.Main.Feels_Like:F1}°C)");
    Console.WriteLine($"💧 Humidity: {r.Main.Humidity}%");
    Console.WriteLine($"💨 Wind: {r.Wind.Speed:F1} m/s");
    Console.WriteLine("---------------------------");
} 
}
