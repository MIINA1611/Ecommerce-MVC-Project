using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using myShop.Domain.Models;
using myShop.Infurastructure.Data;
using myShop.Infurastructure.Repository.IServicesRepository;

namespace myShop.Infurastructure.Repository.Implementation
{
    public class ImagesOfProductRepository : ServicesRepository<ImageOfProduct>,IImagesOfProductRepository
    {
        private readonly AppDbContext _context;
        public ImagesOfProductRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(List<ImageOfProduct> images)
        {
            foreach (var img in images)
            {
                _context.Entry(img).State = EntityState.Modified;
            }
        }
    }
}
