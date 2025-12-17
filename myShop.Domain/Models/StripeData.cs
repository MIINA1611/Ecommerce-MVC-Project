using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.Domain.Models
{
    public class StripeData
    {
        public string SecretKey { get; set; }
        public string PublishableKey { get; set; }
    }
}
