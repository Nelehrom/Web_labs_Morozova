using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Morozova
{
    public partial class _Default : Page
    {
        protected void Page_Error(object sender, EventArgs e)
        {
            var error = Server.GetLastError();
            if (!(error is InvalidOperationException)) return;
            Morozova.Logic.ExceptionUtility.LogException(error, "Default.Page_Error");
            // Let the global handler and ELMAH observe the original exception.
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Вызвать ошибку после входа под администратором: http://localhost:50601/Default.aspx?testError=1
            // Открыть журнал ошибок ELMAH: http://localhost:50601/elmah.axd
            if (Request.IsLocal && Context.User.IsInRole(Morozova.Logic.RoleActions.Role)
                && Request.QueryString["testError"] == "1")
                throw new InvalidOperationException("Учебная проверка обработки исключения.");

        }
    }
}