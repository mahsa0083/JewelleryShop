using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    public  class Country
    {
        public int Id { get; set; }

        
        public string Name { get; set; }

        public string CountryCode { get; set; } // مثل IR یا US

        [MaxLength(10)]
        public string PhoneCode { get; set; } // مثل +98

        public ICollection<City> cities { get; set; }
        public ICollection<Address> addresses { get; set; }

    }
}
