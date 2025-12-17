using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;

namespace myShop.Infurastructure.ViewModel
{
    public class CategoryVM
    {
        public IEnumerable<Category>? Categories { get; set; }
    }
}
