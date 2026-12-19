<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Prokat_Nastolnix_Game.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Регистрация - BoardGame Rental</title>
    <link href="Styles/Site.css" rel="stylesheet" type="text/css" />
    <style>
        .register-container {
            max-width: 450px;
            margin: 50px auto;
            padding: 30px;
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }
        .register-container h1 {
            color: #789477;
            text-align: center;
            margin-bottom: 30px;
        }
        .form-group {
            margin-bottom: 20px;
        }
        .form-group label {
            display: block;
            margin-bottom: 8px;
            color: #666;
            font-weight: bold;
        }
        .form-group input {
            width: 100%;
            padding: 12px;
            border: 1px solid #ddd;
            border-radius: 4px;
            font-size: 14px;
            box-sizing: border-box;
        }
        .form-group input:focus {
            outline: none;
            border-color: #789477;
            background: #fafaf8;
        }
        .btn-register {
            width: 100%;
            padding: 12px;
            background: #789477;
            color: white;
            border: none;
            border-radius: 4px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
        }
        .btn-register:hover {
            background: #666;
        }
        .error-message {
            color: #d32f2f;
            margin-bottom: 15px;
            padding: 10px;
            background: #ffebee;
            border-radius: 4px;
        }
        .success-message {
            color: #388e3c;
            margin-bottom: 15px;
            padding: 10px;
            background: #e8f5e9;
            border-radius: 4px;
        }
        .login-link {
            text-align: center;
            margin-top: 20px;
        }
        .login-link a {
            color: #789477;
            text-decoration: none;
        }
        .login-link a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container">
            <h1>Регистрация</h1>

            <div id="messagePanel" runat="server" visible="false">
                <asp:Literal ID="messageLabel" runat="server"></asp:Literal>
            </div>

            <div class="form-group">
                <label for="txtFullName">Полное имя:</label>
                <asp:TextBox ID="txtFullName" runat="server" Placeholder="Введите ваше ФИО"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtEmail">Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" Placeholder="Введите email"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtPassword">Пароль:</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Введите пароль (минимум 6 символов)"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtConfirmPassword">Повторите пароль:</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" Placeholder="Повторите пароль"></asp:TextBox>
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="Зарегистрироваться" CssClass="btn-register" OnClick="BtnRegister_Click" />

            <div class="login-link">
                Уже есть аккаунт? <a href="Login.aspx">Войдите</a>
            </div>
        </div>
    </form>
</body>
</html>