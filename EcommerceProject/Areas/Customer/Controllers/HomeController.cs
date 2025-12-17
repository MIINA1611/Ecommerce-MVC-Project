using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;
using myShop.Infurastructure.ViewModel;
using X.PagedList.Extensions;

namespace EcommerceProject.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index(int? page)
        {
            var PageNumber = page ?? 1;
            var PageSize = 8;

            ProductVM model = new ProductVM()
            {
                Products = _unitOfWork.Product.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden, wordInclude: "Category").ToList().ToPagedList(PageNumber, PageSize),
                Categories = _unitOfWork.Category.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden),
                Images = _unitOfWork.ImagesOfProduct.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden),
                NewProduct = new NewProduct()
            };
            return View(model);
        }
        public IActionResult Details(Guid Id)
        {
            var product = _unitOfWork.Product.GetBy(x => x.Id == Id);
            if (product == null)
            {
                return NotFound();
            }
            ProductVM model = new ProductVM()
            {
                NewProduct = new NewProduct()
                {
                    Id = product.Id,
                    Name = product.Name,
                    SummaryDescription = product.SummaryDescription,
                    FullDescription = product.FullDescription,
                    Price = product.Price,
                    DiscountPrice = product.DiscountPrice,
                    MainImage = product.MainImage,
                    Quantity = product.Quantity,
                    CurrentStatus = product.CurrentStatus,
                    CategoryId = product.CategoryId,
                    images = _unitOfWork.ImagesOfProduct.GetAll(x => x.ProductId == product.Id && x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden).ToList(),
                    Count = 1,
                },
                Categories = _unitOfWork.Category.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden),
                Products = _unitOfWork.Product.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden && x.Id != Id, wordInclude: "Category"),
            };
            return View("ProductDetail", model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Addtocart(ProductVM model)
        {
            // 1. استرجاع الـ userId بطريقة آمنة
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 2. التحقق مما إذا كان حقل الكمية قد تم ربطه بشكل صحيح
            // إذا لم يتم إرسال Count من النموذج، ستكون قيمته 0. 
            // يجب إضافة تحقق هنا إذا كان يجب منع الكمية صفر.

            // 3. البحث في قاعدة البيانات
            var cartFromDb = _unitOfWork.ShoppingCart.GetBy(x => x.ApplicationUserId == userId && x.ProductId == model.NewProduct.Id);

            // في حال كان موجودًا (تحديث)
            if (cartFromDb != null)
            {
                _unitOfWork.ShoppingCart.IncreaseCount(cartFromDb, model.NewProduct.Count);
            }
            // في حال كان غير موجود (إضافة جديد)
            else
            {
                // 🛑 تم الإصلاح: إنشاء كائن سلة تسوق جديد
                cartFromDb = new ShoppingCart() // تأكد من اسم الـ Model الصحيح
                {
                    ProductId = model.NewProduct.Id,
                    ApplicationUserId = userId,
                    Count = model.NewProduct.Count,
                    // لا تحتاج لتعيين cartFromDb.Id يدويًا إذا كان قاعدة البيانات هي من تنشئه (Identity Key)
                    // ولكن إذا كان ID عبارة عن Guid، فسنبقي على:
                    // Id = Guid.NewGuid(), 
                };

                _unitOfWork.ShoppingCart.Add(cartFromDb);
            }

            // حفظ التغييرات
            _unitOfWork.Complete();

            // العودة إلى صفحة المنتج (قد تحتاج لـ RedirectToAction بدلاً من View)
            return RedirectToAction("Details", new { id = model.NewProduct.Id });

            // ملاحظة: View("ProductDetail", model) ستعيد عرض نفس الصفحة
            // دون تحديث الـ URL، مما قد يسبب مشاكل عند التحديث أو إعادة الإرسال.
        }

        [HttpGet]
        public IActionResult DetailCategory(Guid Id, int? page)
        {
            var PageNumber = page ?? 1;
            var PageSize = 8;
            var products = _unitOfWork.Product.GetAll(x => x.CategoryId == Id && x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden, wordInclude: "Category").ToList().ToPagedList(PageNumber, PageSize);
            ProductVM model = new ProductVM()
            {
                Products = products,
                NewProduct = new NewProduct()
            };
            return View("DetailCategory", model);

        }
        [HttpGet]
        public IActionResult NormalShop(int? page)
        {
            var PageNumber = page ?? 1;
            var PageSize = 8;

            ProductVM model = new ProductVM()
            {
                Products = _unitOfWork.Product.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden, wordInclude: "Category").ToList().ToPagedList(PageNumber, PageSize),
                NewProduct = new NewProduct()
            };
            return View("NormalShop", model);
        }
        public IActionResult SearchProduct(string? searchWord)
        {
            // هنا بنحط اللوجيك بتاعك
            var query = _unitOfWork.Product.GetAll(x =>
                x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden);

            if (!string.IsNullOrEmpty(searchWord))
            {
                // ده الكود اللي كان في الصورة عندك
                query = query.Where(x =>
                    x.Name.Contains(searchWord) ||
                    x.SummaryDescription.Contains(searchWord) ||
                    x.FullDescription.Contains(searchWord)
                ).ToList();
            }

            ProductVM productVM = new ProductVM()
            {
                Products = query
            };

            return View("SearchProduct", productVM);
        }
    }
}
