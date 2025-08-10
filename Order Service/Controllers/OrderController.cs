using Microsoft.AspNetCore.Mvc;
using Order_Service.DTO;

namespace Order_Service.Controllers
{
    [Route("api/orders")]
    [ApiController]
    public class OrderController
    {
        public async Task<ActionResult> PlaceOrder([FromBody] OrderRequest request)
        {
            return null;
        }
    }
}
