public record WeatherResponse(
    string Name,
    SysInfo Sys,
    MainInfo Main,
    List<WeatherInfo> Weather,
    WindInfo Wind
);

public record SysInfo(string Country);
public record MainInfo(double Temp, double Feels_Like, int Humidity);
public record WeatherInfo(string Main, string Description);
public record WindInfo(double Speed);

