<%@ Page Language="C#" Title="Карточка товара" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="Morozova.ProductDetails" %>
<asp:Content ID="Content" ContentPlaceHolderID="MainContent" runat="server">
    <asp:FormView ID="Details" runat="server" ItemType="Morozova.Models.Product" SelectMethod="GetProduct" RenderOuterTable="false">
        <ItemTemplate>
            <h1><%#: Item.ProductName %></h1>
            <img class="img-fluid" src="Catalog/Images/<%#: Item.ImagePath %>" alt="<%#: Item.ProductName %>" />
            <p><%#: Item.Description %></p>
            <p>Артикул <%#: Item.ProductID %></p>
            <strong><%#: string.Format(System.Globalization.CultureInfo.GetCultureInfo("en-US"), "{0:C}", Item.UnitPrice) %></strong>
        <asp:Button runat="server" Text="В корзину" CommandArgument="<%# Item.ProductID %>" OnClick="AddProduct" CausesValidation="false" />\n</ItemTemplate>
        <EmptyDataTemplate><p>Товар не найден.</p></EmptyDataTemplate>
    </asp:FormView>
    <p><a href="ProductList.aspx">Вернуться в каталог</a></p>
</asp:Content>
