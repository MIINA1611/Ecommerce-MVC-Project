using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;

namespace myShop.Infurastructure.ViewModel
{
    public class ShoppingCartVM
    {
        public List<ShoppingCart>? ShoppingCarts { get; set; }
        public ShoppingCart? ShoppingCart { get; set; }
        public OrderHeader? OrderHeader { get; set; }
        public List<OrderHeader>? OrderHeaders { get; set; }
        public List<OrderDetail>? OrderDetails { get; set; }
        public OrderDetail? OrderDetail { get; set; }
        public decimal TotalPriceForAllCarts { get; set; }
        public decimal ShippingPrice { get; set; }
        public decimal subTotalprice { get; set; }


    }
}
