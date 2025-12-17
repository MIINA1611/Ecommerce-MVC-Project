using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Resources;
namespace myShop.Domain.Models
{
    public class Product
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
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
    }
    public class ImageOfProduct
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; }
        public Guid ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
        public int CurrentStatus { get; set; }

    }
}
