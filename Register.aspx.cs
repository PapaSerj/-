using System;

namespace Prokat_Nastolnix_Game
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Валидация
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowMessage("Пожалуйста, заполните все поля", "error");
                return;
            }

            if (password.Length < 6)
            {
                ShowMessage("Пароль должен быть минимум 6 символов", "error");
                return;
            }

            if (password != confirmPassword)
            {
                ShowMessage("Пароли не совпадают", "error");
                return;
            }

            if (!email.Contains("@"))
            {
                ShowMessage("Введите корректный email", "error");
                return;
            }

            // Проверим, нет ли такого email
            if (DatabaseHelper.CheckUserExists(email))
            {
                ShowMessage("Пользователь с таким email уже существует", "error");
                return;
            }

            // Создаём пользователя
            if (DatabaseHelper.CreateUser(fullName, email, password, "client"))
            {
                ShowMessage("Регистрация успешна! <a href='Login.aspx'>Войдите в аккаунт</a>", "success");
                ClearForm();
            }
            else
            {
                ShowMessage("Ошибка при регистрации. Попробуйте позже", "error");
            }
        }

        private void ShowMessage(string message, string type)
        {
            messagePanel.Visible = true;
            messageLabel.Text = $"<div class='{type}-message'>{message}</div>";
        }

        private void ClearForm()
        {
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
        }
    }
}