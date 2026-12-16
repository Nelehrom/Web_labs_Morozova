using System;
using System.ComponentModel.DataAnnotations;
namespace Morozova.Models
{
    public class CartItem
    {
        [Key] public int ItemId { get; set; }
        [Required, StringLength(40)] public string CartId { get; set; }
        public int ProductID { get; set; }
        public virtual Product Product { get; set; }
        public int Quantity { get; set; }
        public DateTime DateCreated { get; set; }
    }
}