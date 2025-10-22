using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace Configuration_WebApi_Core_Demo1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public ConfigController(IConfiguration configuration)
        {
            _configuration = configuration;
            
        }
        [HttpGet]
        public IActionResult GetAppSettings()
        {
            var appname = _configuration["AppSettings:ApplicationName"];
            var appversion=_configuration["AppSettings:Version"];
            return Ok(new { appname, appversion});
        }

    }
}
