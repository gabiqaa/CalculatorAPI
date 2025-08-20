using Microsoft.AspNetCore.Mvc;

namespace CalculatorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpGet("sum")]
        public IActionResult Sum([FromQuery] decimal a, [FromQuery] decimal b)
            => Ok(new { result = a + b });

        [HttpGet("subtract")]
        public IActionResult Subtract([FromQuery] decimal a, [FromQuery] decimal b)
            => Ok(new { result = a - b });

        [HttpGet("multiply")]
        public IActionResult Multiply([FromQuery] decimal a, [FromQuery] decimal b)
            => Ok(new { result = a * b });

        [HttpGet("divide")]
        public IActionResult Divide([FromQuery] decimal a, [FromQuery] decimal b)
            => b == 0
                ? BadRequest(new { error = "Division by zero" })
                : Ok(new { result = a / b });
    }
}