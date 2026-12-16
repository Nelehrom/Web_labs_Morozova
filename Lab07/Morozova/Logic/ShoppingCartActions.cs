using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using Morozova.Models;

namespace Morozova.Logic
{
    public class ShoppingCartActions : IDisposable
    {
        private readonly ProductContext db = new ProductContext();
        private string CartId
        {
            get
            {
                var session = HttpContext.Current.Session;
                if (session["CartId"] == null) session["CartId"] = Guid.NewGuid().ToString("N");
                return (string)session["CartId"];
            }
        }
        private IQueryable<CartItem> Items()
        {
            string id = CartId;
            return db.ShoppingCartItems.Where(x => x.CartId == id);
        }
        public bool AddToCart(int productId)
        {
            if (!db.Products.Any(x => x.ProductID == productId)) return false;
            var item = Items().SingleOrDefault(x => x.ProductID == productId);
            if (item == null)
                db.ShoppingCartItems.Add(new CartItem { CartId = CartId, ProductID = productId, Quantity = 1, DateCreated = DateTime.UtcNow });
            else if (item.Quantity < 999) item.Quantity++;
            db.SaveChanges();
            return true;
        }
        public List<CartItem> GetCartItems() { return Items().Include(x => x.Product).OrderBy(x => x.ItemId).ToList(); }
        public int GetCount() { return Items().Sum(x => (int?)x.Quantity) ?? 0; }
        public decimal GetTotal() { return GetCartItems().Sum(x => (decimal)(x.Product.UnitPrice ?? 0) * x.Quantity); }
        public void UpdateCart(Dictionary<int,int> changes)
        {
            if (changes.Values.Any(q => q < 0 || q > 999)) throw new ArgumentOutOfRangeException("changes");
            foreach (var item in Items().ToList())
            {
                int quantity;
                if (!changes.TryGetValue(item.ItemId, out quantity)) continue;
                if (quantity == 0) db.ShoppingCartItems.Remove(item);
                else item.Quantity = quantity;
            }
            db.SaveChanges();
        }
        public void Dispose() { db.Dispose(); }
    }
}