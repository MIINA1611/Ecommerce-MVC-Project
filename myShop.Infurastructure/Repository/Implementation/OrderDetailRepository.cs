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
    public class OrderDetailRepository : ServicesRepository<OrderDetail>, IOrderDetailRepository
    {
        private readonly AppDbContext _context;
        public OrderDetailRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
