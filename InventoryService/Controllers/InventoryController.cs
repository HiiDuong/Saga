using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace InventoryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private static Dictionary<int, int> _productStock = new()
        {
            { 1, 100 },
            { 2, 50 }
        };

        [HttpPost("reserve")]
        public IActionResult Reserve([FromBody] int productId)
        {
            if (!_productStock.ContainsKey(productId))
                return NotFound("Product not found");

            if (_productStock[productId] > 0)
            {
                _productStock[productId]--;
                Console.WriteLine($"[Inventory] Product {productId} reserved. Remaining: {_productStock[productId]}");
                return Ok();
            }

            return BadRequest("Out of stock");
        }

        [HttpDelete("release")]
        public IActionResult Release([FromBody] int productId)
        {
            if (_productStock.ContainsKey(productId))
            {
                _productStock[productId]++;
                Console.WriteLine($"[Inventory] COMPENSATING: Product {productId} released. Remaining: {_productStock[productId]}");
                return Ok();
            }

            return NotFound();
        }
    }
}