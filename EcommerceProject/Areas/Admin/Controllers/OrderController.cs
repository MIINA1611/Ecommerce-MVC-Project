using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myShop.Domain.Models;
using myShop.Infurastructure.Repository;
using myShop.Infurastructure.ViewModel;
using Stripe;

namespace EcommerceProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = Helper.AdminRole)]
    public class OrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var orderHeader= _unitOfWork.OrderHeader.GetAll(wordInclude:"ApplicationUser");
            var orderHeadersVM = new ShoppingCartVM()
            {
                OrderHeaders = orderHeader
            };
            return View(orderHeadersVM);
        }
        public IActionResult DetailsOrOrder(Guid Id)
        {
            var orderHeader = _unitOfWork.OrderHeader.GetBy(x => x.Id == Id, wordInclude: "ApplicationUser");
            var orderDetails = _unitOfWork.OrderDetail.GetAll(x => x.OrderHeaderId == Id, wordInclude: "Product");
            var orderDetailsVM = new ShoppingCartVM()
            {
                OrderHeader = orderHeader,
                OrderDetails = orderDetails
            };
            return View(orderDetailsVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateDetail(ShoppingCartVM model)
        {
            var orderHeaderFromDb = _unitOfWork.OrderHeader.GetBy(x => x.Id == model.OrderHeader.Id, wordInclude: "ApplicationUser");
            if (ModelState.IsValid)
            {
                orderHeaderFromDb.FirstName = model.OrderHeader.FirstName;
                orderHeaderFromDb.LastName = model.OrderHeader.LastName;
                orderHeaderFromDb.Address = model.OrderHeader.Address;
                orderHeaderFromDb.City = model.OrderHeader.City;
                orderHeaderFromDb.PhoneNumber = model.OrderHeader.PhoneNumber;
                if (model.OrderHeader.Carrier != null)
                {
                    orderHeaderFromDb.Carrier = model.OrderHeader.Carrier;
                }
                if (model.OrderHeader.TrackingNumber != null)
                {
                    orderHeaderFromDb.TrackingNumber = model.OrderHeader.TrackingNumber;
                }
                _unitOfWork.OrderHeader.Update(orderHeaderFromDb);
                _unitOfWork.Complete();
                TempData["Edit"] = "Item has Updated Successfully";
                return RedirectToAction("DetailsOrOrder", new { Id = orderHeaderFromDb.Id });
            }
            return RedirectToAction("DetailsOrOrder", new { Id = orderHeaderFromDb.Id });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StartProcessing(ShoppingCartVM model)
        {

            _unitOfWork.OrderHeader.UpdateStatus(model.OrderHeader.Id, Helper.InProcess, null);
            _unitOfWork.Complete();
            TempData["Edit"] = "Order Status has Updated Successfully";
            return RedirectToAction("DetailsOrOrder", "Order", new { id = model.OrderHeader.Id });

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult StartShipping(ShoppingCartVM model)
        {
            var OrderDetail = _unitOfWork.OrderHeader.GetBy(x => x.Id == model.OrderHeader.Id, wordInclude: "ApplicationUser");
            OrderDetail.Carrier = model.OrderHeader.Carrier;
            OrderDetail.TrackingNumber = model.OrderHeader.TrackingNumber;
            OrderDetail.OrderStatus = Helper.Shipped;
            OrderDetail.ShippingDate = DateTime.Now;
            _unitOfWork.OrderHeader.Update(OrderDetail);
            _unitOfWork.Complete();
            TempData["Edit"] = "Order  has Shipped Successfully";
            return RedirectToAction("DetailsOrOrder", "Order", new { id = model.OrderHeader.Id });

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(ShoppingCartVM model)
        {

            var OrderDetail = _unitOfWork.OrderHeader.GetBy(x => x.Id == model.OrderHeader.Id, wordInclude: "ApplicationUser");
            if (OrderDetail.OrderStatus == Helper.Approved)
            {
                var refundOrder = new RefundCreateOptions
                {
                    Reason = RefundReasons.RequestedByCustomer,
                    PaymentIntent = OrderDetail.PaymentIntentId
                };
                var service = new RefundService();
                Refund refund = service.Create(refundOrder);
                _unitOfWork.OrderHeader.UpdateStatus(model.OrderHeader.Id, Helper.Cancelled, Helper.Refund);
            }
            else
            {
                _unitOfWork.OrderHeader.UpdateStatus(model.OrderHeader.Id, Helper.Cancelled, Helper.Cancelled);
            }
            _unitOfWork.Complete();
            TempData["Edit"] = "Order has Cancelled Successfully";
            return RedirectToAction("DetailsOrOrder", "Order", new { id = model.OrderHeader.Id });

        }
    }
}
