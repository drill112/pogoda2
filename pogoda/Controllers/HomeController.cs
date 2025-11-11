using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using WeatherForecastApp.Models;

namespace WeatherForecastApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly string apiKey = "d850d314500867e9575013b4ef85ebd6";

        public IActionResult Index()
        {
            return View(new WeatherViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(string city)
        {
            var model = new WeatherViewModel();

            if (string.IsNullOrWhiteSpace(city))
            {
                model.Error = "Введите название города.";
                return View(model);
            }

            try
            {
                using var httpClient = new HttpClient();

                var urlCurrent = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric&lang=ru";
                var responseCurrent = await httpClient.GetAsync(urlCurrent);

                if (!responseCurrent.IsSuccessStatusCode)
                {
                    model.Error = "Город не найден. Проверьте название.";
                    return View(model);
                }

                var dataCurrent = JObject.Parse(await responseCurrent.Content.ReadAsStringAsync());

                model.Current = new WeatherInfo
                {
                    City = dataCurrent["name"]?.ToString(),
                    Description = dataCurrent["weather"]?[0]?["description"]?.ToString(),
                    Icon = dataCurrent["weather"]?[0]?["icon"]?.ToString(),
                    Temp = (double)dataCurrent["main"]?["temp"],
                    TempMin = (double)dataCurrent["main"]?["temp_min"],
                    TempMax = (double)dataCurrent["main"]?["temp_max"],
                    WindSpeed = (double)dataCurrent["wind"]?["speed"],
                    Date = DateTime.Now
                };

                var urlForecast = $"https://api.openweathermap.org/data/2.5/forecast?q={city}&appid={apiKey}&units=metric&lang=ru";
                var responseForecast = await httpClient.GetAsync(urlForecast);

                if (responseForecast.IsSuccessStatusCode)
                {
                    var dataForecast = JObject.Parse(await responseForecast.Content.ReadAsStringAsync());
                    model.Hourly = dataForecast["list"]?
                        .Take(6)
                        .Select(i => new HourlyForecast
                        {
                            Time = DateTime.Parse(i["dt_txt"]!.ToString()).ToString("HH:mm"),
                            Description = i["weather"]?[0]?["description"]?.ToString(),
                            Icon = i["weather"]?[0]?["icon"]?.ToString(),
                            Temp = (double)i["main"]?["temp"],
                            WindSpeed = (double)i["wind"]?["speed"]
                        })
                        .ToList();
                }
                else
                {
                    model.Hourly = new List<HourlyForecast>();
                }
            }
            catch (Exception ex)
            {
                model.Error = "Ошибка при получении данных: " + ex.Message;
            }

            return View(model);
        }
    }
}
