using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;

namespace myShop.Infurastructure.Repository.IServicesRepository
{
    public interface ICategoryRepository : IServicesRepository<Category>
    {
        public void Update(Category category);
    }
}
