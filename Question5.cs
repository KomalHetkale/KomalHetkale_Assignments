using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Question5_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Question5 : ControllerBase
    {
        // Temporary in-memory list
        static List<string> data = new List<string>();

        // GET method
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(data);
        }

        // POST method
        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            data.Add(value);
            return Ok("Data added successfully");
        }
    }
}
