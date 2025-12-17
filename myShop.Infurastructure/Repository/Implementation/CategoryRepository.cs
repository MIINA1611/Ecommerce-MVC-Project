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
    public class CategoryRepository : ServicesRepository<Category>, ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public void Update(Category category)
        {
            var Oldcategory = _context.Categories.FirstOrDefault(c => c.Id == category.Id);
            if (Oldcategory != null)
            {
                Oldcategory.Name = category.Name;
                Oldcategory.Description = category.Description;
                Oldcategory.ImageUrl = category.ImageUrl;
                _context.Categories.Update(Oldcategory);
            }
        }
    }
}
