namespace Order_Service.DTO
{
    public class OrderLineItemRequest
    {
        public long Id { get; set; }
        public string SkuCode { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}