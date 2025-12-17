using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;

namespace EcommerceProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Helper.AdminRole)]
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var categories = _unitOfWork.Category.GetAll(x => x.CurrentStatus != (int)Helper.CurrentStatusOfProduct.Hiden);
            return View("Index", categories);
        }
        public IActionResult Add()
        {
            var category = new Category();
            return View("Add",category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveAdd(Category newcategory)
        {
            newcategory.Id = Guid.NewGuid();
            newcategory.CurrentStatus = (int)Helper.CurrentStatusOfProduct.Active;
            if (ModelState.IsValid)
            {
                var file = HttpContext.Request.Form.Files;
                if (file.Count > 0)
                {
                    string ImageName = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                    var fileStream = new FileStream(Path.Combine(@"wwwroot/", Helper.ImagePathCategory, ImageName), FileMode.Create);
                    file[0].CopyTo(fileStream);
                    newcategory.ImageUrl = ImageName;
                }

                _unitOfWork.Category.Add(newcategory);
                _unitOfWork.Complete();
                TempData["Create"] = "Item Created Successfully";
                return RedirectToAction("Index");
            }

            return View("Add", newcategory);
        }
        public IActionResult Edit(Guid id)
        {
            var category = _unitOfWork.Category.GetBy(x => x.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            return View("Edit", category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Category category, Guid Id)
        {
            var categoryFromDb = _unitOfWork.Category.GetBy(x => x.Id == Id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var file = HttpContext.Request.Form.Files;
                if (file.Count > 0)
                {
                    string ImageName = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                    var fileStream = new FileStream(Path.Combine(@"wwwroot/", Helper.ImagePathCategory, ImageName), FileMode.Create);
                    file[0].CopyTo(fileStream);
                    categoryFromDb.ImageUrl = ImageName;
                }
                else
                {
                    categoryFromDb.ImageUrl = categoryFromDb.ImageUrl;
                }
                categoryFromDb.Name = category.Name;
                categoryFromDb.Description = category.Description;
                _unitOfWork.Category.Update(categoryFromDb);
                _unitOfWork.Complete();
                TempData["Edit"] = "Item Edited Successfully";
                return RedirectToAction("Index");
            }
            return View("Edit", category);
        }
        public IActionResult Delete(Guid Id)
        {
            var categoryFromDb = _unitOfWork.Category.GetBy(x => x.Id == Id);
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            categoryFromDb.CurrentStatus = (int)Helper.CurrentStatusOfProduct.Hiden;
            _unitOfWork.Category.Update(categoryFromDb);
            _unitOfWork.Complete();
            return RedirectToAction("Index");
        }
    }
}