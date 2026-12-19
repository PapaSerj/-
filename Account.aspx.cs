using System;

namespace Prokat_Nastolnix_Game
{
    public partial class Account : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadUserInfo();
            }
        }

        private void LoadUserInfo()
        {
            lblFullName.Text = Session["FullName"]?.ToString() ?? "—";
            lblEmail.Text = Session["Email"]?.ToString() ?? "—";
            lblRole.Text = Session["Role"]?.ToString() == "client" ? "Клиент" : "Администратор";
        }
    }
}