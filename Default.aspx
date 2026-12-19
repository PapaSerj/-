<%@ Page Title="Главная" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Prokat_Nastolnix_Game.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container">
        <div class="hero-section">
            <h1>BoardGame Rental</h1>
            <p>Твой уютный уголок настольных игр<br/>Прокат игр для незабываемых вечеров</p>
            <a href="#catalog" class="hero-button">Смотреть каталог</a>
        </div>

        <div class="catalog-section" id="catalog">
            <h2 class="section-title">Наш каталог</h2>
            
            <div class="games-grid" runat="server" id="gamesContainer">
                <!-- Игры будут загружены динамически -->
            </div>
        </div>
    </div>

    <script>
        function addToCart(gameId) {
            fetch(`Default.aspx?action=addCart&gameId=${gameId}`, { method: 'GET' })
                .then(() => {
                    alert('✓ Игра добавлена в корзину!');
                    setTimeout(() => window.location.href = 'Cart.aspx', 500);
                })
                .catch(e => console.error('Ошибка:', e));
        }
    </script>
</asp:Content>