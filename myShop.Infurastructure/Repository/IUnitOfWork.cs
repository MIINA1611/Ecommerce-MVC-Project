using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Infurastructure.Repository.IServicesRepository;

namespace myShop.Infurastructure.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Category { get; }
        IProductRepository Product { get; }
        IApplicationUserRepository ApplicationUser { get; }
        IOrderHeaderRepository OrderHeader { get; }
        IOrderDetailRepository OrderDetail { get; }
        IImagesOfProductRepository ImagesOfProduct { get; }
        IShoppingCartRepository ShoppingCart { get; }
        IWishListRepository WishList { get; }
        int Complete();

    }
}
