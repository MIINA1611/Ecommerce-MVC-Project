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
    public class OrderHeaderRepository : ServicesRepository<OrderHeader>, IOrderHeaderRepository
    {
        private readonly AppDbContext _context; 
        public OrderHeaderRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(OrderHeader orderHeader)
        {
         _context.OrderHeaders.Update(orderHeader);
        }

        public void UpdateStatus(Guid Id, string orderStatus, string? paymentStatus = null)
        {
            var Orderheader= _context.OrderHeaders.FirstOrDefault(u => u.Id == Id);
            if(Orderheader != null)
            {
                Orderheader.OrderStatus = orderStatus;
                if (paymentStatus != null)
                {
                    Orderheader.PaymentStatus = paymentStatus;
                }
            }

        }
    }
}
