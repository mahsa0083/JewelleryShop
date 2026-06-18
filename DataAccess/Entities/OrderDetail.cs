using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities
{
    public class OrderDetail
    {
        public int Id { get; set; }


        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; } = 1;

        public decimal PriceAtPurchase { get; set; } //ققیمت در لحظه
        public Order Order { get; set; }
        public ICollection<Product> Product { get; set; }
    }
}