using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;

namespace EcommerceProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Helper.AdminRole)]
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var users = _unitOfWork.ApplicationUser.GetAll(x=>x.Id!=userId);
            return View("Index",users);
        }
        public IActionResult LockUnlock(string Id)
        {
            var user = _unitOfWork.ApplicationUser.GetBy(x => x.Id == Id);
            if (user == null)
            {
                return NotFound();
            }
            if (user.LockoutEnd == null || user.LockoutEnd < DateTime.Now)
            {
                user.LockoutEnd = DateTime.Now.AddYears(1);
            }
            else
            {
                user.LockoutEnd = DateTime.Now;
            }
            _unitOfWork.Complete();
                return RedirectToAction("Index", "User", new { area = "Admin" });
        }
        public IActionResult Delete(string Id)
        {
            var user = _unitOfWork.ApplicationUser.GetBy(x => x.Id == Id);
            if (user == null)
            {
                return NotFound();
            }
            _unitOfWork.ApplicationUser.DeleteAlways(user);
            _unitOfWork.Complete();
            return RedirectToAction("Index");
        }
    }
}
