using Microsoft.AspNetCore.Mvc;
using StringCalculator.Models;
using StringCalculator.Services;

namespace StringCalculator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly ICalculatorService _calculatorService;

        public CalculatorController(ICalculatorService calculatorService)
        {
            _calculatorService = calculatorService;
        }

        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] CalculateRequest request)
        {
            try
            {
                // Implementation for calculation logic
                var result = _calculatorService.Calculate(request.Expression);
                return Ok(new CalculateResponse
                {
                    Expression = request.Expression,
                    Result = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (DivideByZeroException)
            {
                return BadRequest(new { error = "Division by zero is not allowed." });
            }
            catch (OverflowException)
            {
                return BadRequest(new { error = "Calculation exceeds the supported range." });
            }
        }
    }
}
