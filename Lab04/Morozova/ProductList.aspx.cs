using System.Linq;
using System.Web.ModelBinding;
using Morozova.Models;

namespace Morozova
{
    public partial class ProductList : System.Web.UI.Page
    {
        public System.Collections.Generic.IEnumerable<Product> GetProducts([QueryString("id")] int? id)
        {
            using (var db = new ProductContext())
            {
                var products = db.Products.AsQueryable();
                if (id > 0)
                    products = products.Where(p => p.CategoryID == id);
                return products.OrderBy(p => p.ProductID).ToList();
            }
        }
    }
}
