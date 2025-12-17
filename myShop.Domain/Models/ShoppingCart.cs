using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myShop.Domain.Models
{
    public class ShoppingCart
    {
        public Guid Id { get; set; }
        public string ApplicationUserId { get; set; }
        public Guid ProductId { get; set; }
        [Range(1, 100, ErrorMessage = "The number of cart must be between 1 and 100.")]
        public int Count { get; set; }
        [ForeignKey("ProductId")]
        public Product? Product { get; set; }
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }
    }
}
