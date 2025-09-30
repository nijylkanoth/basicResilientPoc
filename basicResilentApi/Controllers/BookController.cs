using basicResilientApi.CustomAttributes;
using Microsoft.AspNetCore.Mvc;

namespace basicResilientApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [UseResiliencePipeline("defaultpipe")]
    public class BookController : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Book - Hello World !");
        }
    }
}
