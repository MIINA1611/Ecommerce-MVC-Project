using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.Domain.Models
{
    public class WishList
    {
        public Guid Id { get; set; }
        public string ApplicationUserId { get; set; }
        public Guid ProductId { get; set; }
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
    }
}
