using System.Diagnostics;
using EcommerceProject.Models;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;
using myShop.Infurastructure.ViewModel;
using X.PagedList.Extensions;

namespace EcommerceProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult CategoryForCustomerPage()
        {
            var categories = _unitOfWork.Category.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden);
            CategoryVM categoryVM = new CategoryVM()
            {
                Categories = categories
            };
            return View("_Customer", categoryVM);

        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
