using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public  class Address
    {
        public int Id { get; set; }
        public string Title     { get; set; }
        public int CountryId { get; set; }
        public bool IsAtive { get; set; }
         public string AddressCaption { get; set; }
        public int AddressSub {  get; set; }
        
        public int CustomerId {  get; set; }
        
        public Customer customer { get; set; }
        public Country country { get; set; }

    }
}
