<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Prokat_Nastolnix_Game.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Вход - BoardGame Rental</title>
    <link href="Styles/Site.css" rel="stylesheet" type="text/css" />
    <style>
        .login-container {
            max-width: 400px;
            margin: 100px auto;
            padding: 30px;
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0,0,0,0.1);
        }
        .login-container h1 {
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
        .btn-login {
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
        .btn-login:hover {
            background: #666;
        }
        .error-message {
            color: #d32f2f;
            margin-bottom: 15px;
            padding: 10px;
            background: #ffebee;
            border-radius: 4px;
        }
        .register-link {
            text-align: center;
            margin-top: 20px;
        }
        .register-link a {
            color: #789477;
            text-decoration: none;
        }
        .register-link a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <h1>Вход в аккаунт</h1>

            <div id="messagePanel" runat="server" visible="false">
                <asp:Literal ID="messageLabel" runat="server"></asp:Literal>
            </div>

            <div class="form-group">
                <label for="txtEmail">Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" Placeholder="Введите email"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="txtPassword">Пароль:</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Введите пароль"></asp:TextBox>
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Войти" CssClass="btn-login" OnClick="BtnLogin_Click" />

            <div class="register-link">
                Нет аккаунта? <a href="Register.aspx">Зарегистрируйтесь</a>
            </div>
        </div>
    </form>
</body>
</html>