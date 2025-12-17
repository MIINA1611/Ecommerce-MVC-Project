using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;

namespace myShop.Infurastructure.Repository.IServicesRepository
{
    public interface IOrderHeaderRepository : IServicesRepository<OrderHeader>
    {
        public void Update(OrderHeader orderHeader);
        public void UpdateStatus(Guid Id, string orderStatus, string? paymentStatus = null);
    }
}
