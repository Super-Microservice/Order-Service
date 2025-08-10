using System.ComponentModel.DataAnnotations;

namespace Order_Service.Model
{
    public class Order
    {
        [Key]
        public long Id { get; set; }
        public string orderNumber { get; set; }
        //one to many
        public virtual ICollection<OrderLineItems> orderLineItems { get; set; } = new List<OrderLineItems>();
    }
}
