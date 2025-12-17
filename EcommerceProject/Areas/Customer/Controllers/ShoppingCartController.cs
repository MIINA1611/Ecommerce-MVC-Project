using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;
using myShop.Infurastructure.ViewModel;
using Stripe;
using Stripe.Checkout;

namespace EcommerceProject.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class ShoppingCartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public ShoppingCartController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
      //  [Authorize]
        public IActionResult DisplayCart(ShoppingCartVM model)
        {
            decimal totalPrice = 0;
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;
            string userId = claim;
            var carts = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == userId, wordInclude:"Product");
            foreach (var item in carts)
            {
                totalPrice += item.Product.Price * item.Count;
            }
            ShoppingCartVM cartVm = new ShoppingCartVM()
            {
                ShoppingCarts = carts,
                subTotalprice = totalPrice,
                ShippingPrice = 10,
            };
            return View("Carts", cartVm);
        }
        public IActionResult Plus(Guid Id)
        {
            var shoppingcart = _unitOfWork.ShoppingCart.GetBy(x => x.Id == Id);
            if(shoppingcart.Count < 1 || shoppingcart.Count>100)
            {
                return RedirectToAction("DisplayCart");
            }
            _unitOfWork.ShoppingCart.IncreaseCount(shoppingcart, 1);
            _unitOfWork.Complete();
            var count = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == shoppingcart.ApplicationUserId).ToList().Count;
            HttpContext.Session.SetInt32(Helper.SessionKey, count);
            return RedirectToAction("DisplayCart");
        }
        public IActionResult Mines(Guid Id)
        {
            var shoppingcart = _unitOfWork.ShoppingCart.GetBy(x => x.Id == Id);
            if (shoppingcart.Count < 2 || shoppingcart.Count > 100)
            {
                return RedirectToAction("DisplayCart");
            }
            _unitOfWork.ShoppingCart.DecreaseCount(shoppingcart, 1);
            _unitOfWork.Complete();
            var count = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == shoppingcart.ApplicationUserId).ToList().Count;
            HttpContext.Session.SetInt32(Helper.SessionKey, count);
            return RedirectToAction("DisplayCart");
        }
        public IActionResult Delete(Guid Id)
        {
            var shoppingcart = _unitOfWork.ShoppingCart.GetBy(x => x.Id == Id);
            _unitOfWork.ShoppingCart.DeleteAlways(shoppingcart);
            _unitOfWork.Complete();
            var count = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == shoppingcart.ApplicationUserId).ToList().Count;
            HttpContext.Session.SetInt32(Helper.SessionKey, count);
            return RedirectToAction("DisplayCart");
        }
        [Authorize]
        [HttpGet]
        public IActionResult Checkout()
        {
            decimal totalPrice = 0;
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var shoppingCart= _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == userId, wordInclude: "Product");
            foreach (var item in shoppingCart)
            {
                totalPrice += item.Product.Price * item.Count;
            }
            var user= _unitOfWork.ApplicationUser.GetBy(x => x.Id == userId);
            ShoppingCartVM cartVm = new ShoppingCartVM()
            {
                ShoppingCarts = shoppingCart,
                subTotalprice = totalPrice,
                ShippingPrice = 10,
                OrderHeader = new OrderHeader()
                {
                    ApplicationUserId = userId,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Address = user.Address,
                    City = user.City,
                    PhoneNumber = user.PhoneNumber,
                    TotalPriced = totalPrice + 10
                }
            };
            return View("Checkout", cartVm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult CheckOutPost(ShoppingCartVM model)
        {
            decimal totalPriceForAllCarts = 0;
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var shoppingCart = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == userId, wordInclude: "Product");

            // تهيئة رأس الطلب (OrderHeader)
            model.OrderHeader.Id = Guid.NewGuid();
            model.OrderHeader.OrderDate = DateTime.Now;
            model.OrderHeader.OrderStatus = Helper.Pending;
            model.OrderHeader.PaymentStatus = Helper.Pending;
            model.OrderHeader.ApplicationUserId = userId;

            foreach (var item in shoppingCart)
            {
                totalPriceForAllCarts += item.Product.Price * item.Count;
            }

            // إضافة رسوم الشحن (10)
            model.OrderHeader.TotalPriced = totalPriceForAllCarts + 10;
            _unitOfWork.OrderHeader.Add(model.OrderHeader);
            _unitOfWork.Complete(); // حفظ رأس الطلب

            // إضافة تفاصيل الطلب (OrderDetails)
            foreach (var item in shoppingCart)
            {
                OrderDetail orderDetail = new OrderDetail
                {
                    Id = Guid.NewGuid(),
                    OrderHeaderId = model.OrderHeader.Id,
                    ProductId = item.ProductId,
                    Count = item.Count,
                    Price = item.Product.Price
                };
                _unitOfWork.OrderDetail.Add(orderDetail);
            }
            // حفظ تفاصيل الطلب مرة واحدة بعد الحلقة لتحسين الأداء
            _unitOfWork.Complete();


            // 1. ✅ إصلاح النطاق (Domain) ليصبح ديناميكيًا
            var domain = $"{Request.Scheme}://{Request.Host.Value}/";

            var options = new SessionCreateOptions
            {
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment",
                SuccessUrl = domain + $"Customer/ShoppingCart/OrderConfermation?id={model.OrderHeader.Id}",
                CancelUrl = domain + $"Customer/ShoppingCart/DisplayCart",
            };

            // 2. ✅ إرسال المنتجات بالسعر الأصلي
            foreach (var cart in shoppingCart)
            {
                var sessionLineOtions = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(cart.Product.Price * 100), // السعر الأصلي فقط (بالسنت)
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = cart.Product.Name,
                        },
                    },
                    Quantity = cart.Count,
                };
                options.LineItems.Add(sessionLineOtions);
            }

            // 3. ✅ إضافة رسوم الشحن كبند منفصل
            var shippingFee = 10m; // قيمة رسوم الشحن
            if (shippingFee > 0)
            {
                var shippingOptions = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(shippingFee * 100), // 1000 سنت = 10 دولارات
                        Currency = "usd",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "Shipping and Handling Fee",
                        },
                    },
                    Quantity = 1,
                };
                options.LineItems.Add(shippingOptions);
            }

            // ... بقية الكود لـ Stripe
            var service = new SessionService();
            Session session = service.Create(options);
            model.OrderHeader.SessionId = session.Id;
            _unitOfWork.Complete();

            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }
        public IActionResult OrderConfermation(Guid Id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orderHeader = _unitOfWork.OrderHeader.GetBy(x => x.Id == Id);
             orderHeader.PaymentDate = DateTime.Now;
            var service = new SessionService();
            Session session = service.Get(orderHeader.SessionId);
            if (session.PaymentStatus.ToLower() == "paid")
            {
                _unitOfWork.OrderHeader.UpdateStatus(Id, Helper.Approved, Helper.Approved);
                orderHeader.PaymentIntentId = session.PaymentIntentId;
                _unitOfWork.Complete();
            }
            var cartList = _unitOfWork.ShoppingCart.GetAll(x => x.ApplicationUserId == userId, wordInclude: "Product");
            _unitOfWork.ShoppingCart.DeleteRange(cartList);
            _unitOfWork.Complete();
            return View(Id);
        }

    }
}
