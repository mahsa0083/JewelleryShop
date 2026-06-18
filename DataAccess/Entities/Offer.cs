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
    public class Offer
    {
        public int Id { get; set; }

        
        public string CodeOffer { get; set; } 

        public WagesType Type { get; set; } 

       
        public decimal Value { get; set; } 

     
        public decimal? MaxDiscountAmount { get; set; } 

        
        public decimal? MinOrderAmount { get; set; }

        public DateTime? StartDate { get; set; } 

        public DateTime? EndDate { get; set; } 

        public int? UsageLimit { get; set; } 

        public int UsedCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public ICollection<Product>Products { get; set; }

    }
}

