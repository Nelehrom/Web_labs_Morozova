using System.Linq;
using System.Web.ModelBinding;
using Morozova.Models;

namespace Morozova
{
    public partial class ProductDetails : System.Web.UI.Page
    {
        protected void AddProduct(object sender, System.EventArgs e)
        {
            var button = (System.Web.UI.WebControls.Button)sender;
            using (var cart = new Morozova.Logic.ShoppingCartActions()) cart.AddToCart(int.Parse(button.CommandArgument));
            Response.Redirect("~/ShoppingCart.aspx");
        }
        public Product GetProduct([QueryString("productID")] int? productID)
        {
            if (!productID.HasValue) return null;
            using (var db = new ProductContext())
                return db.Products.FirstOrDefault(p => p.ProductID == productID.Value);
        }
    }
}
