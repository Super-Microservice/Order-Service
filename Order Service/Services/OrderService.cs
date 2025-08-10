using Order_Service.DTO;
using Order_Service.Model;

namespace Order_Service.Services
{
    public class OrderService
    {
        public void placeOrder(OrderRequest request)
        {
            Order order = new Order();
            order.orderNumber = Guid.NewGuid().ToString();

            order.orderLineItems = new List<OrderLineItems>();
            foreach (var item in request.OrderLineItems)
            {
                OrderLineItems orderLineItem = new OrderLineItems
                {
                    SkuCode = item.SkuCode,
                    Price = item.Price,
                    Quantity = item.Quantity
                };
                order.orderLineItems.Add(orderLineItem);
            }

        }
    }
}
