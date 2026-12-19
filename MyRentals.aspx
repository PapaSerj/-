<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyRentals.aspx.cs" Inherits="Prokat_Nastolnix_Game.MyRentals" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1000px; margin: 50px auto; padding: 20px;">
        <h1 style="color: #789477; margin-bottom: 30px;">📋 Мои аренды</h1>

        <div id="successMessage" runat="server" visible="false" style="background: #e8f5e9; color: #388e3c; padding: 15px; border-radius: 4px; margin-bottom: 20px;">
            ✓ Заказ успешно оформлен!
        </div>

        <div id="emptyRentals" runat="server" visible="false" style="text-align: center; padding: 50px; background: #f9f9f9; border-radius: 8px;">
            <h3 style="color: #666;">У вас пока нет арендованных игр</h3>
            <p><a href="Default.aspx" style="color: #789477; text-decoration: none;">← Перейти к каталогу</a></p>
        </div>

        <div id="rentalsContent" runat="server" visible="false">
            <div id="rentalsList" runat="server">
            </div>
        </div>
    </div>
</asp:Content>