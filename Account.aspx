<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Account.aspx.cs" Inherits="Prokat_Nastolnix_Game.Account" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 600px; margin: 50px auto; padding: 30px; background: white; border-radius: 8px; box-shadow: 0 2px 8px rgba(0,0,0,0.1);">
        <h1 style="color: #789477; margin-bottom: 30px;">👤 Мой кабинет</h1>

        <div style="margin-bottom: 20px;">
            <label style="color: #666; font-weight: bold;">Полное имя:</label>
            <div style="padding: 12px; background: #f9f9f9; border-radius: 4px; margin-top: 5px;">
                <asp:Label ID="lblFullName" runat="server"></asp:Label>
            </div>
        </div>

        <div style="margin-bottom: 20px;">
            <label style="color: #666; font-weight: bold;">Email:</label>
            <div style="padding: 12px; background: #f9f9f9; border-radius: 4px; margin-top: 5px;">
                <asp:Label ID="lblEmail" runat="server"></asp:Label>
            </div>
        </div>

        <div style="margin-bottom: 20px;">
            <label style="color: #666; font-weight: bold;">Роль:</label>
            <div style="padding: 12px; background: #f9f9f9; border-radius: 4px; margin-top: 5px;">
                <asp:Label ID="lblRole" runat="server"></asp:Label>
            </div>
        </div>

        <div style="margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd;">
            <h3 style="color: #789477;">Быстрые ссылки</h3>
            <ul style="list-style: none; padding: 0;">
                <li style="margin-bottom: 10px;">
                    <a href="MyRentals.aspx" style="color: #789477; text-decoration: none; font-weight: bold;">📋 Мои аренды</a>
                </li>
                <li style="margin-bottom: 10px;">
                    <a href="Default.aspx" style="color: #789477; text-decoration: none; font-weight: bold;">🎲 Перейти в каталог</a>
                </li>
                <li>
                    <a href="Logout.aspx" style="color: #d32f2f; text-decoration: none; font-weight: bold;">🚪 Выход</a>
                </li>
            </ul>
        </div>
    </div>
</asp:Content>