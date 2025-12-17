using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;
using myShop.Infurastructure.ViewModel;

namespace EcommerceProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Helper.AdminRole)]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public ProductController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }   
        public IActionResult Index()
        {
            var products = _unitOfWork.Product.GetAll(wordInclude:"Category");
            ProductVM Allproducsts = new ProductVM()
            {
                Products = products,
                NewProduct = new NewProduct(),
                Categories = new List<Category>()
            };
            return View("Index", Allproducsts);
        }
        [HttpGet]
        public IActionResult Add()
        {
            ProductVM Allproducsts = new ProductVM()
            {
                NewProduct = new NewProduct(),
                Categories = _unitOfWork.Category.GetAll(x=>x.CurrentStatus!= (int)Helper.CurrentStatusOfProduct.Hiden)
            };
            return View("Add",Allproducsts);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(ProductVM product)
        {
            product.NewProduct.Id = Guid.NewGuid();
            product.NewProduct.CurrentStatus = (int)Helper.CurrentStatusOfProduct.Active;
            if (ModelState.IsValid)
            {
                var files = HttpContext.Request.Form.Files;

                if (files.Count > 0)
                {
                    for (int i = 0; i < files.Count; i++)
                    {
                        var file = files[i];
                        string imageName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        var filePath = Path.Combine(@"wwwroot/", Helper.ImagePath, imageName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(fileStream);
                        }

                        if (i == 0)
                        {
                            // أول صورة نخليها MainImage
                            product.NewProduct.MainImage = imageName;
                        }
                        else
                        {
                            if (product.NewProduct.images.Count < 7)
                            {
                                // باقي الصور إضافية
                                product.NewProduct.images.Add(new ImageOfProduct
                                {
                                    Id = Guid.NewGuid(),
                                    ImageUrl = imageName,
                                    ProductId = product.NewProduct.Id,
                                    CurrentStatus = (int)Helper.CurrentStatusOfProduct.Active
                                });
                            }
                            else
                            {
                                break;
                            }

                        }
                    }
                }
                else
                {
                    // لو مفيش صور مرفوعة، نسيب الـ MainImage زي ما هي
                    product.NewProduct.MainImage = product.NewProduct.MainImage;
                }
                Product SavePro= new Product()
                {
                    Id = product.NewProduct.Id,
                    Name = product.NewProduct.Name,
                    SummaryDescription = product.NewProduct.SummaryDescription,
                    FullDescription = product.NewProduct.FullDescription,
                    Price = product.NewProduct.Price,
                    DiscountPrice = product.NewProduct.DiscountPrice,
                    MainImage = product.NewProduct.MainImage,
                    Quantity = product.NewProduct.Quantity,
                    images = product.NewProduct.images,
                    CurrentStatus = product.NewProduct.CurrentStatus,
                    CategoryId = product.NewProduct.CategoryId
                };
                _unitOfWork.Product.Add(SavePro);
                _unitOfWork.Complete();
                TempData["Create"] = "Item Created Successfully";
                return RedirectToAction("Index");
            }
            return View("Add", product);
        }
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var OldProduct = _unitOfWork.Product.GetBy(x => x.Id == id,wordInclude:"Category");
            var AllImages = _unitOfWork.ImagesOfProduct.GetAll(x => x.ProductId == id);
            ProductVM oldproducstsVM = new ProductVM()
            {
                Products = new List<Product>(),
                NewProduct = new NewProduct()
                {
                    Id = OldProduct.Id,
                    Name = OldProduct.Name,
                    SummaryDescription = OldProduct.SummaryDescription,
                    FullDescription = OldProduct.FullDescription,
                    Price = OldProduct.Price,
                    DiscountPrice = OldProduct.DiscountPrice,
                    Quantity = OldProduct.Quantity,
                    CategoryId = OldProduct.CategoryId,
                    MainImage = OldProduct.MainImage,
                    images =AllImages
                },
                
                Categories = _unitOfWork.Category.GetAll(x=>x.CurrentStatus!= (int)Helper.CurrentStatusOfProduct.Hiden)

            };
            return View("Edit", oldproducstsVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(ProductVM model, Guid Id)
        {
            var OldProduct = _unitOfWork.Product.GetBy(x => x.Id == Id,wordInclude: "images");
            if (OldProduct == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                OldProduct.Name = model.NewProduct.Name;
                OldProduct.SummaryDescription = model.NewProduct.SummaryDescription;
                OldProduct.FullDescription = model.NewProduct.FullDescription;
                OldProduct.Price = model.NewProduct.Price;
                OldProduct.DiscountPrice = model.NewProduct.DiscountPrice;
                OldProduct.Quantity = model.NewProduct.Quantity;
                OldProduct.CategoryId = model.NewProduct.CategoryId;
                OldProduct.images = OldProduct.images ?? new List<ImageOfProduct>();
                OldProduct.CurrentStatus = (int)Helper.CurrentStatusOfProduct.Active;
                var mainImageFile = HttpContext.Request.Form.Files["MainImageFile"];
                if (mainImageFile != null && mainImageFile.Length > 0)
                {
                    string mainImageName = Guid.NewGuid().ToString() + Path.GetExtension(mainImageFile.FileName);
                    var mainPath = Path.Combine("wwwroot", Helper.ImagePath, mainImageName);

                    using (var stream = new FileStream(mainPath, FileMode.Create))
                    {
                        mainImageFile.CopyTo(stream);
                    }

                    // حذف الصورة القديمة إن وجدت
                    if (!string.IsNullOrEmpty(OldProduct.MainImage))
                    {
                        var oldMainPath = Path.Combine("wwwroot", Helper.ImagePath, OldProduct.MainImage);
                        if (System.IO.File.Exists(oldMainPath))
                            System.IO.File.Delete(oldMainPath);
                    }

                    // تحديث الصورة الأساسية
                    OldProduct.MainImage = mainImageName;
                }
                // else لو مفيش صورة جديدة، يفضل الـ MainImage القديمة كما هي

                // ========================
                // 2️⃣ حفظ الصور الإضافية
                // ========================
                // رفع الصور الجديدة
                var extraImages = HttpContext.Request.Form.Files.GetFiles("ImagesFiles");

                if (extraImages != null && extraImages.Count > 0)
                {
                    foreach (var file in extraImages)
                    {
                        if (OldProduct.images.Count < 7)
                        {
                            string imageName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string imagePath = Path.Combine("wwwroot", Helper.ImagePath, imageName);

                            using (var stream = new FileStream(imagePath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }

                            // ✅ أضف الصورة الجديدة بشكل صريح إلى الـ DbSet
                            var newImage = new ImageOfProduct
                            {
                                Id = Guid.NewGuid(),
                                ImageUrl = imageName,
                                ProductId = OldProduct.Id,
                                CurrentStatus = (int)Helper.CurrentStatusOfProduct.Active
                            };

                            _unitOfWork.ImagesOfProduct.Add(newImage);
                        }
                        else break;
                    }
                }

                TempData["Edit"] = "Item Updated Successfully";
                _unitOfWork.Product.Update(OldProduct);
                _unitOfWork.Complete();
                return RedirectToAction("Index");
            }
            TempData["Warning"] = "Somthing Have Errors";

            return View("Edit", OldProduct);
        }

        public IActionResult HiddenProduct(Guid Id)
        {
            var OldProduct = _unitOfWork.Product.GetBy(x => x.Id == Id);
            if (OldProduct == null)
            {
                return NotFound();
            }
            OldProduct.CurrentStatus = (int)Helper.CurrentStatusOfProduct.Hiden;
            _unitOfWork.Complete();
            return RedirectToAction("Index");
        }

        public IActionResult ShowProduct(Guid Id)
        {
            var OldProduct = _unitOfWork.Product.GetBy(x => x.Id == Id);
            if (OldProduct == null)
            {
                return NotFound();
            }
            OldProduct.CurrentStatus = (int)Helper.CurrentStatusOfProduct.Active;
            _unitOfWork.Complete();
            return RedirectToAction("Index");
        }
        public IActionResult DeleteImage(Guid Id)
        {
            var image = _unitOfWork.ImagesOfProduct.GetBy(x => x.Id == Id);
            if (image == null)
            {
                return Json(new { success = false, message = "Image not found" });
            }

            var filePath = Path.Combine(@"wwwroot/", Helper.ImagePath, image.ImageUrl);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _unitOfWork.ImagesOfProduct.DeleteAlways(image);

            _unitOfWork.Complete();

            return Json(new { success = true });
        }
    }
}

