using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;
using myShop.Infurastructure.ViewModel;

namespace EcommerceProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Helper.AdminRole)]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var OrderAprroved = _unitOfWork.OrderHeader.GetAll(u => u.OrderStatus == Helper.Approved).ToList().Count();
            var AllOrders = _unitOfWork.OrderHeader.GetAll().ToList().Count();
            var UserRegestraion = _unitOfWork.ApplicationUser.GetAll(x => x.Id != userId).ToList().Count();
            var AllProducts = _unitOfWork.Product.GetAll().ToList().Count();
            ViewData["OrderAprroved"] = OrderAprroved;
            ViewData["AllOrders"] = AllOrders;
            ViewData["UserRegestraion"] = UserRegestraion;
            ViewData["AllProducts"] = AllProducts;
            return View("Index");
        }
        public IActionResult OrderApproved()
        {
            var AllOrderApproved = _unitOfWork.OrderHeader.GetAll(x => x.OrderStatus == Helper.Approved, wordInclude: "ApplicationUser").ToList();
            return View(AllOrderApproved);
        }
    }
}
