using Microsoft.AspNetCore.Mvc;

namespace DotNetDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        [HttpGet]
        public string Get()
        {
            return "Hello from Jenkins Pipeline!";
        }
    }
}
