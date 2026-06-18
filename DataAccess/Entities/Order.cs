using DataAccess.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities
{
    public class Order
    {
       
        public int Id { get; set; }

        public string OrderCode { get; set; } // کد فاکتور

        public DateTime OrderDate { get; set; } = DateTime.Now; 

       
        public decimal TotalPrice { get; set; } // قیمت نهایی کل فاکتور در زمان خرید

        public OrderStatus Status { get; set; } // وضعیت سفارش (انام شما)

        
        public int CustomerId { get; set; }

       
        public  Customer Customer { get; set; }

        public  ICollection<OrderDetail> OrderDetails { get; set; }

    }
}