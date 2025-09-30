using basicResilientApi.CustomAttributes;
using Microsoft.AspNetCore.Mvc;

namespace basicResilientApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [UseResiliencePipeline("aggressivepipe")]
    public class InventoryController : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Inventory - Hello World !");
        }
    }
}
