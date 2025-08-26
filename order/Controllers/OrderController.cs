using Microsoft.AspNetCore.Mvc;

namespace order.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly CheckoutApiClient _checkoutClient;

        public OrderController(CheckoutApiClient checkoutClient)
        {
            _checkoutClient = checkoutClient;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] object order)
        {
            Console.WriteLine($"Order criado: {order}");

            await _checkoutClient.NotifyCheckoutAsync(order);

            return Ok(new { message = "Order criado e Checkout notificado!" });
        }
    }
}
