namespace Order_Service.DTO
{
    public class OrderRequest
    {
        public List<OrderLineItemRequest> OrderLineItems { get; set; }
    }
}
