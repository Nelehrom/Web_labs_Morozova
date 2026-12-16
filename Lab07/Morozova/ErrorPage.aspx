<%@ Page Language="C#" %>
<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        bool missing = Request.QueryString["code"]=="404";
        Response.StatusCode = missing ? 404 : 500; Response.TrySkipIisCustomErrors = true;
        Summary.Text = missing ? "Страница не найдена." : "Не удалось выполнить запрос.";
    }
</script>
<!DOCTYPE html><html lang="ru"><head><meta charset="utf-8"/><title>Ошибка — Morozova Toys</title></head>
<body><main><h1><asp:Literal ID="Summary" runat="server"/></h1><p>Проверьте адрес или вернитесь в каталог.</p>
<a runat="server" href="~/ProductList.aspx">Открыть каталог</a></main></body></html>