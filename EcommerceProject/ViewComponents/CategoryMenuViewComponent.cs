using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;

namespace EcommerceProject.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryMenuViewComponent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _unitOfWork.Category.GetAll(x=>x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden);
            return View(categories);
        }
    }
}
