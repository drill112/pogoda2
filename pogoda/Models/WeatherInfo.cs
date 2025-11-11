namespace WeatherForecastApp.Models
{
    public class WeatherInfo
    {
        public string City { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public double Temp { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public double WindSpeed { get; set; }
        public DateTime Date { get; set; }
    }

    public class HourlyForecast
    {
        public string Time { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public double Temp { get; set; }
        public double WindSpeed { get; set; }
    }

    public class WeatherViewModel
    {
        public WeatherInfo Current { get; set; }
        public List<HourlyForecast> Hourly { get; set; }
        public string Error { get; set; }
    }
}

