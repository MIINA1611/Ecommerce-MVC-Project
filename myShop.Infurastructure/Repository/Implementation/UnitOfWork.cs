using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;
using myShop.Infurastructure.Data;
using myShop.Infurastructure.Repository.IServicesRepository;

namespace myShop.Infurastructure.Repository.Implementation
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepository Category { get;private set; }

        public IProductRepository Product { get; private set; }

        public IApplicationUserRepository ApplicationUser { get; private set; }

        public IOrderHeaderRepository OrderHeader { get; private set; }

        public IOrderDetailRepository OrderDetail { get; private set; }
        public IWishListRepository WishList { get; private set; }
        public IShoppingCartRepository ShoppingCart { get; private set; }
        public IImagesOfProductRepository ImagesOfProduct { get; private set; }
        

        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Category = new CategoryRepository(_context);
            Product = new ProductRepository(_context);
            ApplicationUser = new ApplicationUserRepository(_context);
            OrderHeader = new OrderHeaderRepository(_context);
            OrderDetail = new OrderDetailRepository(_context);
            WishList = new WishListRepository(_context);
            ShoppingCart = new ShoppingCartRepository(_context);
            ImagesOfProduct = new ImagesOfProductRepository(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
