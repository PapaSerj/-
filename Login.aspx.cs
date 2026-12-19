using System;

namespace Prokat_Nastolnix_Game
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Пожалуйста, введите email и пароль", "error");
                return;
            }

            // Проверяем учётные данные
            User user = DatabaseHelper.GetUserByEmailAndPassword(email, password);

            if (user != null)
            {
                // Сохраняем пользователя в сессию
                Session["UserId"] = user.UserId;
                Session["FullName"] = user.FullName;
                Session["Email"] = user.Email;
                Session["Role"] = user.Role;

                // Перенаправляем на главную
                Response.Redirect("Default.aspx");
            }
            else
            {
                ShowMessage("Неверный email или пароль", "error");
            }
        }

        private void ShowMessage(string message, string type)
        {
            messagePanel.Visible = true;
            messageLabel.Text = $"<div class='{type}-message'>{message}</div>";
        }
    }
}