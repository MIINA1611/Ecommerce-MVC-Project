using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Models;
using myShop.Domain.Resources;
namespace myShop.Infurastructure.ViewModel
{
    public class ProductVM
    {
        public IEnumerable<Product>? Products { get; set; }
        public IEnumerable<Category>? Categories { get; set; }
        public IEnumerable<ImageOfProduct>? Images { get; set; }
        public ShoppingCart? ShoppingCart { get; set; }
        public NewProduct? NewProduct { get; set; }
    }
    public class NewProduct
    {
        public Guid Id { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "ProductNameReq")]
        [MaxLength(400, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MaxLengthOfProduct")]
        [MinLength(3, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MinLength")]
        public string Name { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "SummaryDes")]
        public string SummaryDescription { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "FullDes")]
        public string FullDescription { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "PriceReq")]
        [Range(0.01, double.MaxValue, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MinPrice")]
        public decimal Price { get; set; }
        [Range(0.01, double.MaxValue, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MinPrice")]
        public decimal? DiscountPrice { get; set; }
        public string? MainImage { get; set; }
        public int Quantity { get; set; }
        public List<ImageOfProduct>? images { get; set; } = new List<ImageOfProduct>();
        public int CurrentStatus { get; set; }
        public Guid CategoryId { get; set; }
        public int Count { get; set; }
    }
}
