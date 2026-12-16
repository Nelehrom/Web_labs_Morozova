using System.Linq;
using System.Web.ModelBinding;
using Morozova.Models;

namespace Morozova
{
    public partial class ProductDetails : System.Web.UI.Page
    {
        public Product GetProduct([QueryString("productID")] int? productID)
        {
            if (!productID.HasValue) return null;
            using (var db = new ProductContext())
                return db.Products.FirstOrDefault(p => p.ProductID == productID.Value);
        }
    }
}
