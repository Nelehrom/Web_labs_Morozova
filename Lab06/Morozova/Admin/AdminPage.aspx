<%@ Page Language="C#" Title="Администрирование" MasterPageFile="~/Site.Master" %>
<%@ Import Namespace="System.Linq" %>
<%@ Import Namespace="Morozova.Models" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;
        using (var db = new ProductContext())
        {
            Categories.DataSource=db.Categories.OrderBy(c => c.CategoryName).ToList(); Categories.DataBind();
            Products.DataSource=db.Products.OrderBy(p => p.ProductName).ToList(); Products.DataBind();
        }
    }
    protected void AddProduct(object sender, EventArgs e)
    {
        Page.Validate("add"); if (!Page.IsValid) return;
        decimal price; int category;
        if (!decimal.TryParse(Price.Text.Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture, out price) || price <= 0 ||
            !int.TryParse(Categories.SelectedValue,out category) || !Photo.HasFile || Photo.PostedFile.ContentLength > 2*1024*1024 ||
            string.IsNullOrWhiteSpace(NameBox.Text) || NameBox.Text.Trim().Length > 100 ||
            string.IsNullOrWhiteSpace(Description.Text) || Description.Text.Trim().Length > 10000)
        { Feedback.Text="Проверьте данные товара и выберите изображение размером до 2 МБ."; return; }
        string filename=Guid.NewGuid().ToString("N")+".png";
        string path=Server.MapPath("~/Catalog/Images/"+filename);
        string thumb=Server.MapPath("~/Catalog/Images/Thumbs/"+filename);
        bool saved=false;
        try
        {
            using (var db=new ProductContext())
            {
                if (!db.Categories.Any(c=>c.CategoryID==category)) { Feedback.Text="Категория не найдена."; return; }
                using (var image=System.Drawing.Image.FromStream(Photo.FileContent,true,true))
                {
                    if ((long)image.Width*image.Height>16000000) { Feedback.Text="Изображение слишком большое."; return; }
                    using(var picture=new System.Drawing.Bitmap(image)) picture.Save(path,System.Drawing.Imaging.ImageFormat.Png);
                    double scale=Math.Min(1,150.0/Math.Max(image.Width,image.Height));
                    using(var small=new System.Drawing.Bitmap(image,Math.Max(1,(int)(scale*image.Width)),Math.Max(1,(int)(scale*image.Height))))
                        small.Save(thumb,System.Drawing.Imaging.ImageFormat.Png);
                }
                db.Products.Add(new Product { ProductName=NameBox.Text.Trim(), Description=Description.Text.Trim(),
                    CategoryID=category, UnitPrice=(double)price, ImagePath=filename });
                db.SaveChanges(); saved=true;
            }
        }
        catch (ArgumentException) { Feedback.Text="Файл не удалось прочитать как изображение."; return; }
        finally { if (!saved) { System.IO.File.Delete(path); System.IO.File.Delete(thumb); } }
        Response.Redirect("AdminPage.aspx");
    }
    protected void RemoveProduct(object sender,EventArgs e)
    {
        int id;if (!int.TryParse(Products.SelectedValue,out id)) return;
        using(var db=new ProductContext())
        {
            var product=db.Products.FirstOrDefault(p=>p.ProductID==id);
            if(product!=null){ db.Products.Remove(product);db.SaveChanges(); }
        }
        Response.Redirect("AdminPage.aspx");
    }
</script>
<asp:Content runat="server" ContentPlaceHolderID="MainContent">
<h1>Администрирование каталога</h1><h2>Добавить товар</h2>
<p>Название<br/><asp:TextBox ID="NameBox" runat="server" MaxLength="100"/><asp:RequiredFieldValidator runat="server" ControlToValidate="NameBox" ValidationGroup="add" ErrorMessage="Введите название."/></p>
<p>Категория<br/><asp:DropDownList ID="Categories" runat="server" DataTextField="CategoryName" DataValueField="CategoryID"/></p>
<p>Описание<br/><asp:TextBox ID="Description" runat="server" TextMode="MultiLine"/><asp:RequiredFieldValidator runat="server" ControlToValidate="Description" ValidationGroup="add" ErrorMessage="Введите описание."/></p>
<p>Цена, $<br/><asp:TextBox ID="Price" runat="server"/><asp:RegularExpressionValidator runat="server" ControlToValidate="Price" ValidationGroup="add" ValidationExpression="^[0-9]+([.,][0-9]{1,2})?$" ErrorMessage="Введите цену с точностью до центов."/></p>
<p>Изображение<br/><asp:FileUpload ID="Photo" runat="server" accept="image/png,image/jpeg"/></p>
<asp:Button runat="server" Text="Добавить товар" ValidationGroup="add" OnClick="AddProduct"/><asp:Label ID="Feedback" runat="server"/>
<h2>Удалить товар</h2><asp:DropDownList ID="Products" runat="server" DataTextField="ProductName" DataValueField="ProductID"/>
<asp:Button runat="server" Text="Удалить выбранный товар" CausesValidation="false" OnClick="RemoveProduct"/>
</asp:Content>