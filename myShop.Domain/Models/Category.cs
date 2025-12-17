using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using myShop.Domain.Resources;

namespace myShop.Domain.Models
{
    public class Category
    {
        public Guid Id { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "CategoryName")]
        [MaxLength(20, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MaxLength")]
        [MinLength(3, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MinLength")]
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public int CurrentStatus { get; set; }
    }
}
