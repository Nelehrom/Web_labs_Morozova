using System.Linq;
using System.Web.ModelBinding;
using Morozova.Models;

namespace Morozova
{
    public partial class ProductList : System.Web.UI.Page
    {
        protected void AddProduct(object sender, System.EventArgs e)
        {
            var button = (System.Web.UI.WebControls.Button)sender;
            using (var cart = new Morozova.Logic.ShoppingCartActions()) cart.AddToCart(int.Parse(button.CommandArgument));
            Response.Redirect("~/ShoppingCart.aspx");
        }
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
