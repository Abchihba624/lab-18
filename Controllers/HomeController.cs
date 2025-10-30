using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;

namespace lab18.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Пользователь открыл главную страницу");
            return View();
        }

        public IActionResult TestError()
        {
            _logger.LogError("Произошла тестовая ошибка");
            throw new Exception("Это тестовая ошибка для мониторинга");
        }
    }
}
