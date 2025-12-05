using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrder([FromBody] OrderRequest request)
        {
            Console.WriteLine($"[Order] Starting SAGA for Order {request.OrderId}...");

            var client = _httpClientFactory.CreateClient();

            // STEP 1: Reserve Inventory
            var inventoryUrl = "http://localhost:5001/api/inventory/reserve";
            var inventoryResponse = await client.PostAsJsonAsync(inventoryUrl, request.ProductId);

            if (!inventoryResponse.IsSuccessStatusCode)
            {
                return BadRequest("Failed to reserve inventory. Order cancelled.");
            }

            Console.WriteLine("[Order] Inventory reserved. Proceeding to payment...");

            // STEP 2: Process Payment
            var paymentUrl = "http://localhost:5002/api/payment/process";
            var paymentResponse = await client.PostAsJsonAsync(paymentUrl, request.OrderId);

            if (paymentResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("[Order] Payment success. Order Completed!");
                return Ok("Order placed successfully!");
            }

            // STEP 3: COMPENSATION
            Console.WriteLine("[Order] Payment failed! Initiating Rollback...");

            var compensateUrl = "http://localhost:5001/api/inventory/release";

            var requestMessage = new HttpRequestMessage(HttpMethod.Delete, compensateUrl)
            {
                Content = JsonContent.Create(request.ProductId)
            };

            var compensateResponse = await client.SendAsync(requestMessage);

            if (compensateResponse.IsSuccessStatusCode)
            {
                Console.WriteLine("[Order] Compensation successful: Inventory released.");
                return BadRequest("Payment failed. Inventory reservation was rolled back.");
            }
            else
            {
                Console.WriteLine("[Order] CRITICAL: Compensation failed!");
                return StatusCode(500, "System invalid state.");
            }
        }
    }

    public class OrderRequest
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
    }
}
