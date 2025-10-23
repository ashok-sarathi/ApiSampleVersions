using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ApiSampleVersions.Controllers
{
    [ApiVersion("1")]
    [ApiVersion("2")]
    [Route("api/v{v:apiVersion}/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [MapToApiVersion("1")]
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new string[] { "value1 from v1.0", "value2 from v1.0" });
        }

        [MapToApiVersion("2")]
        [ProducesResponseType<string[]>(StatusCodes.Status200OK)]
        [HttpGet]
        public IActionResult GetV2()
        {
            return Ok(new string[] { "value1 from v2.0", "value2 from v2.0" });
        }
    }
}
