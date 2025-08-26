using Microsoft.AspNetCore.Mvc;

namespace checkout.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckoutController : ControllerBase
    {
        [HttpPost("notify")]
        public IActionResult Notify([FromBody] object data)
        {
            Console.WriteLine($"Checkout recebeu: {data}");
            return Ok(new { message = "Checkout recebeu o pedido com sucesso!" });
        }
    }
}
