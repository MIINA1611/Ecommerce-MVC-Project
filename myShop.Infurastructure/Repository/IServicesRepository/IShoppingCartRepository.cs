using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;

namespace myShop.Infurastructure.Repository.IServicesRepository
{
    public interface IShoppingCartRepository : IServicesRepository<ShoppingCart>
    {
        public void Update(ShoppingCart shoppingCart);
        public int IncreaseCount(ShoppingCart shoppingCart, int count);
        public int DecreaseCount(ShoppingCart shoppingCart, int count);
    }
}
