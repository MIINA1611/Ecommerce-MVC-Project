using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.Domain.Models
{
    public static class Helper
    {
        //Status Of Order
        public static string Pending = "Pending";
        public static string Approved = "Approved";
        public static string InProcess = "Processing";
        public static string Shipped = "Shipped";
        public static string Cancelled = "Cancelled";
        public static string Refund = "Refunded";

        //Role Of User
        public const string Admin = "Admin";
        public const string Customer = "Customer";

        public const string AdminRole= "Admin";
        public const string CustomerRole = "Customer";
        //Status Of Product
        public enum CurrentStatusOfProduct
        {
            Active= 1,
            Hiden= 0
        }

        public const string ImagePath = "ProductImages/";
        public const string ImageSavedinPath = "/ProductImages/";

        public const string ImagePathCategory = "CategoryImages/";
        public const string ImageSavedinPathCategory = "/CategoryImages/";
        public const string SessionKey = "ShoppingCartSession";

    }
}
