using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;

namespace ShopProject.ViewComponents
{
    public class ShoppingCartViewComponent : ViewComponent
    {
        private readonly IUnitOfWork _unitOfWork;
        public ShoppingCartViewComponent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var claimsIdentity = User.Identity as ClaimsIdentity;
            var claim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
            {
                // هنا معناه إن مفيش UserId في الـ Claims (يعني غالباً مش لوج إن)
                HttpContext.Session.Clear();
                return View(0); // أو RedirectToAction("Login", "Account");
            }

                 string userId = claim.Value;
      
                if(HttpContext.Session.GetInt32(Helper.SessionKey)!=null)
                {
                    return View(HttpContext.Session.GetInt32(Helper.SessionKey));
                }
                else
                {
                    HttpContext.Session.SetInt32(Helper.SessionKey, _unitOfWork.ShoppingCart.GetAll(c => c.ApplicationUserId == userId).ToList().Count);
                    return View(HttpContext.Session.GetInt32(Helper.SessionKey));
                }
        }
    }
}
