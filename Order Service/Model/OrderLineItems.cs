using System.ComponentModel.DataAnnotations;

namespace Order_Service.Model
{
    public class OrderLineItems
    {
        [Key]
        public long Id { get; set; }
        public string SkuCode { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        //Foreign key to Order
        public long OrderId { get; set; }

        // Navigation property to Order
        public virtual Order Order { get; set; }

    }
}