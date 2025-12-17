using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using myShop.Domain.Resources;
namespace myShop.Domain.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "FirstName")]
        [MaxLength(20, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MaxLength")]
        [MinLength(3, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MinLength")]
        public string FirstName { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "LastName")]
        [MaxLength(20, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MaxLength")]
        [MinLength(3, ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "MinLength")]
        public string LastName { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "EmailReq")]
        public string Email { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "PhoneNumber")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "Address")]
        public string Address { get; set; }
        [Required(ErrorMessageResourceType = typeof(Resource_en_Models), ErrorMessageResourceName = "City")]
        public string City { get; set; }
    }
}
