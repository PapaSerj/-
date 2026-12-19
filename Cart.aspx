<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="Prokat_Nastolnix_Game.Cart" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="max-width: 1000px; margin: 50px auto; padding: 20px;">
        <h1 style="color: #789477; margin-bottom: 30px;">🛒 Корзина товаров</h1>

        <div id="messagePanel" runat="server" visible="false">
            <asp:Literal ID="messageLabel" runat="server"></asp:Literal>
        </div>

        <div id="emptyCart" runat="server" visible="false" style="text-align: center; padding: 50px; background: #f9f9f9; border-radius: 8px;">
            <h3 style="color: #666;">Корзина пуста 😢</h3>
            <p><a href="Default.aspx" style="color: #789477; text-decoration: none;">← Вернуться к каталогу</a></p>
        </div>

        <div id="cartContent" runat="server" visible="false">
            <table style="width: 100%; border-collapse: collapse; margin-bottom: 30px;">
                <thead>
                    <tr style="background: #f5f5f5; border-bottom: 2px solid #789477;">
                        <th style="padding: 12px; text-align: left; color: #789477;">Игра</th>
                        <th style="padding: 12px; text-align: center; color: #789477;">Кол-во</th>
                        <th style="padding: 12px; text-align: right; color: #789477;">Цена/день</th>
                        <th style="padding: 12px; text-align: center; color: #789477;">Действие</th>
                    </tr>
                </thead>
                <tbody id="cartItems" runat="server">
                </tbody>
            </table>

            <div style="background: #f9f9f9; padding: 20px; border-radius: 8px; margin-bottom: 30px;">
                <div style="margin-bottom: 15px;">
                    <label style="display: block; margin-bottom: 8px; color: #666; font-weight: bold;">📅 Дата начала аренды:</label>
                    <asp:TextBox ID="txtRentalDate" runat="server" TextMode="Date" style="padding: 10px; border: 1px solid #ddd; border-radius: 4px; font-size: 14px; width: 200px;"></asp:TextBox>
                </div>

                <div style="margin-bottom: 15px;">
                    <label style="display: block; margin-bottom: 8px; color: #666; font-weight: bold;">📅 Дата возврата:</label>
                    <asp:TextBox ID="txtReturnDate" runat="server" TextMode="Date" style="padding: 10px; border: 1px solid #ddd; border-radius: 4px; font-size: 14px; width: 200px;"></asp:TextBox>
                </div>

                <div style="background: white; padding: 15px; border-radius: 4px; margin-bottom: 20px;">
                    <div style="font-size: 18px; font-weight: bold; color: #789477;">
                        Количество дней: <span id="daysCount">0</span>
                    </div>
                    <div style="font-size: 20px; font-weight: bold; color: #d32f2f; margin-top: 10px;">
                        Итого: <span id="totalPrice">0</span> ₽
                    </div>
                </div>

                <asp:Button ID="btnCheckout" runat="server" Text="✓ Оформить заказ" OnClick="BtnCheckout_Click" 
                    style="padding: 12px 24px; background: #789477; color: white; border: none; border-radius: 4px; font-size: 16px; font-weight: bold; cursor: pointer; width: 100%;" />
            </div>

            <p style="text-align: center;">
                <a href="Default.aspx" style="color: #789477; text-decoration: none;">← Продолжить покупки</a>
            </p>
        </div>
    </div>

    <script>
        function updateTotal() {
            const rentalDate = new Date(document.getElementById('<%= txtRentalDate.ClientID %>').value);
            const returnDate = new Date(document.getElementById('<%= txtReturnDate.ClientID %>').value);

            if (rentalDate && returnDate && returnDate > rentalDate) {
                const days = Math.ceil((returnDate - rentalDate) / (1000 * 60 * 60 * 24));
                document.getElementById('daysCount').innerText = days;

                // Расчёт общей стоимости (отправим на сервер)
                fetch('Cart.aspx?action=calcPrice&days=' + days, { method: 'GET' })
                    .then(r => r.text())
                    .then(total => {
                        document.getElementById('totalPrice').innerText = total;
                    });
            }
        }

        document.getElementById('<%= txtRentalDate.ClientID %>').addEventListener('change', updateTotal);
        document.getElementById('<%= txtReturnDate.ClientID %>').addEventListener('change', updateTotal);
    </script>
</asp:Content>