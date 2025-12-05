using Microsoft.AspNetCore.Mvc;
using System;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        [HttpPost("process")]
        public IActionResult ProcessPayment([FromBody] int orderId)
        {
            bool shouldFail = (orderId % 2 != 0);

            if (shouldFail)
            {
                Console.WriteLine($"[Payment] Payment failed for Order {orderId}");
                return BadRequest("Insufficient funds");
            }

            Console.WriteLine($"[Payment] Payment success for Order {orderId}");
            return Ok();
        }
    }
}