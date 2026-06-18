using DataAccess.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public class Product
    {
        
        public int Id { get; set; }

       
        public string Name { get; set; }

        
        public string CodeKala { get; set; } // کدکالا

        
        public int GoldCarat { get; set; } = 18; // عیار طلا 

        
        public decimal Weight { get; set; } // وزن کل به گرم (۳ رقم اعشار برای سوت)

        public WagesType WagesType { get; set; } // نوع اجرت: درصدی یا مبلغ ثابت

        
        public decimal WagesAmount { get; set; } // مقدار اجرت (مثلاً 15 درصد یا 300,000 تومان)

       
        public decimal ProfitPercentage { get; set; } = 7.00m; // درصد سود گالری - پیش‌فرض 7 درصد

     
        public decimal StoneWeight { get; set; } = 0.000m; // وزن سنگ/نگین (در صورت وجود)

       
        public decimal StonePrice { get; set; } = 0.00m; // قیمت سنگ/نگین (در صورت وجود)

        public int StockQuantity { get; set; } = 1; // موجودی انبار

        public decimal? Offer { get; set; }
        public StatusProduct Status { get; set; }
        public int CategoryId { get; set; }
        public int OrderId {  get; set; }
        public int CartId { get; set; } 
        public DateTime CreatAt { get; set; }


        [ForeignKey("CategoryId")]
        public  Category Category { get; set; }
        public ICollection<Order> order {  get; set; }
        public ICollection<Cart> Carts { get; set; }
        public ICollection<Offer>   offer { get; set; }


    }
}
