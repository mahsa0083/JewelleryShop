using DataAccess.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities
{
    public class Cart
    {
       //قیمت لحطه ای هست و باید محاسبه شود 
        public int Id { get; set; }

        public int CustomerId { get; set; }
        public int ProductId { get; set; }

        public int Quantity { get; set; } = 1;

        public OrderStatus cartSatus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public  Customer Customer { get; set; }
        public ICollection< Product> product { get; set; }


    }
}