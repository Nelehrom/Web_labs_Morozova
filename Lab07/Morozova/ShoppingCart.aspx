<%@ Page Language="C#" Title="Корзина" MasterPageFile="~/Site.Master" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindCart(); }
    private void BindCart()
    {
        using (var cart = new Morozova.Logic.ShoppingCartActions())
        {
            Lines.DataSource = cart.GetCartItems(); Lines.DataBind();
            Total.Text = cart.GetTotal().ToString("C", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
            Save.Visible = Lines.Rows.Count > 0;
        }
    }
    protected void UpdateCart(object sender, EventArgs e)
    {
        var changes = new System.Collections.Generic.Dictionary<int,int>();
        foreach (GridViewRow row in Lines.Rows)
        {
            int qty = 0;
            if (!((CheckBox)row.FindControl("Remove")).Checked &&
                (!int.TryParse(((TextBox)row.FindControl("Qty")).Text, out qty) || qty < 0 || qty > 999))
            { Message.Text = "Введите целое количество от 0 до 999."; return; }
            changes[(int)Lines.DataKeys[row.RowIndex].Value] = qty;
        }
        using (var cart = new Morozova.Logic.ShoppingCartActions()) cart.UpdateCart(changes);
        Response.Redirect("~/ShoppingCart.aspx");
    }
</script>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
<h1>Корзина</h1>
<asp:GridView ID="Lines" runat="server" DataKeyNames="ItemId" AutoGenerateColumns="false" CssClass="table" EmptyDataText="Корзина пуста.">
<Columns><asp:TemplateField HeaderText="Товар"><ItemTemplate><%#: Eval("Product.ProductName") %></ItemTemplate></asp:TemplateField>
<asp:TemplateField HeaderText="Цена, $"><ItemTemplate><%#: Eval("Product.UnitPrice","{0:F2}") %></ItemTemplate></asp:TemplateField>
<asp:TemplateField HeaderText="Количество"><ItemTemplate><asp:TextBox ID="Qty" runat="server" Text='<%# Eval("Quantity") %>' MaxLength="3" Columns="3" /></ItemTemplate></asp:TemplateField>
<asp:TemplateField HeaderText="Удалить"><ItemTemplate><asp:CheckBox ID="Remove" runat="server" /></ItemTemplate></asp:TemplateField></Columns></asp:GridView>
<p>Итого: <asp:Label ID="Total" runat="server" /></p><asp:Label ID="Message" runat="server" />
<asp:Button ID="Save" runat="server" Text="Обновить корзину" OnClick="UpdateCart" />
<a href="ProductList.aspx">Продолжить покупки</a></asp:Content>