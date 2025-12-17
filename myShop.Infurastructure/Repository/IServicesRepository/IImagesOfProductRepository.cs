using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;
namespace myShop.Infurastructure.Repository.IServicesRepository
{
    public interface IImagesOfProductRepository : IServicesRepository<ImageOfProduct>
    {
        void Update(List<ImageOfProduct> imageOfProduct);
    }
}
