<%@ Page Language="C#" Title="Каталог" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductList.aspx.cs" Inherits="Morozova.ProductList" %>
<asp:Content ID="Content" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Каталог игрушек</h1>
    <asp:ListView ID="Products" runat="server" ItemType="Morozova.Models.Product" SelectMethod="GetProducts" GroupItemCount="4">
        <LayoutTemplate><div><asp:PlaceHolder runat="server" ID="groupPlaceholder" /></div></LayoutTemplate>
        <GroupTemplate><div class="catalog-grid"><asp:PlaceHolder runat="server" ID="itemPlaceholder" /></div></GroupTemplate>
        <ItemTemplate><article>
            <a href="ProductDetails.aspx?productID=<%#: Item.ProductID %>">
                <img src="Catalog/Images/Thumbs/<%#: Item.ImagePath %>" alt="<%#: Item.ProductName %>" />
                <h2 class="h5"><%#: Item.ProductName %></h2>
            </a>
            <p><%#: string.Format(System.Globalization.CultureInfo.GetCultureInfo("en-US"), "{0:C}", Item.UnitPrice) %></p>
        <asp:Button runat="server" Text="В корзину" CommandArgument="<%# Item.ProductID %>" OnClick="AddProduct" CausesValidation="false" />\n</article></ItemTemplate>
        <EmptyDataTemplate><p>В этой категории пока нет товаров.</p></EmptyDataTemplate>
    </asp:ListView>
</asp:Content>
