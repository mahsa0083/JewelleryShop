using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string Lname { get; set; }
        public string Phone { get; set; }

        public string PostalCode { get; set; }  
        public string Password { get; set; }

        public bool IsAtive { get; set; }


        public ICollection<Address> addresses { get; set; }
        public ICollection<Order>  orders { get; set; } 
        public Cart cart { get; set; }  
    }
}
