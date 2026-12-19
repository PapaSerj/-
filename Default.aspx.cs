using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace Prokat_Nastolnix_Game
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Обработка AJAX запроса на добавление в корзину
            string action = Request.QueryString["action"];
            if (action == "addCart" && int.TryParse(Request.QueryString["gameId"], out int gameId))
            {
                AddToCart(gameId);
                Response.Write("OK");
                Response.End();
                return;
            }

            if (!IsPostBack)
            {
                LoadGames();
            }
        }

        private void LoadGames()
        {
            List<Game> games = DatabaseHelper.GetAllGames();

            foreach (var game in games)
            {
                // Создаём карточку игры
                HtmlGenericControl card = new HtmlGenericControl("div");
                card.Attributes["class"] = "game-card";
                card.Style.Add("background", "white");
                card.Style.Add("border-radius", "8px");
                card.Style.Add("padding", "15px");
                card.Style.Add("box-shadow", "0 2px 8px rgba(0,0,0,0.1)");
                card.Style.Add("text-align", "center");

                // Название
                HtmlGenericControl nameDiv = new HtmlGenericControl("div");
                nameDiv.Style.Add("font-size", "18px");
                nameDiv.Style.Add("font-weight", "bold");
                nameDiv.Style.Add("color", "#789477");
                nameDiv.Style.Add("margin-bottom", "10px");
                nameDiv.InnerText = game.GameName;
                card.Controls.Add(nameDiv);

                // Категория
                HtmlGenericControl categoryDiv = new HtmlGenericControl("div");
                categoryDiv.Style.Add("display", "inline-block");
                categoryDiv.Style.Add("background", "#e8d7f1");
                categoryDiv.Style.Add("color", "#666");
                categoryDiv.Style.Add("padding", "6px 12px");
                categoryDiv.Style.Add("border-radius", "4px");
                categoryDiv.Style.Add("font-size", "12px");
                categoryDiv.Style.Add("margin-bottom", "10px");
                categoryDiv.InnerText = game.CategoryName;
                card.Controls.Add(categoryDiv);

                // Информация
                HtmlGenericControl infoDiv = new HtmlGenericControl("div");
                infoDiv.Style.Add("color", "#666");
                infoDiv.Style.Add("font-size", "13px");
                infoDiv.Style.Add("margin-bottom", "10px");
                infoDiv.Style.Add("line-height", "1.6");
                infoDiv.InnerHtml = $"<div>Игроки: {game.MinPlayers}-{game.MaxPlayers}</div>" +
                    $"<div>Возраст: {game.AgeLimit}+</div>" +
                    $"<div>Время: {game.DurationMinutes} мин</div>" +
                    $"<div>Доступно: {game.QuantityAvailable} из {game.QuantityTotal}</div>";
                card.Controls.Add(infoDiv);

                // Цена
                HtmlGenericControl priceDiv = new HtmlGenericControl("div");
                priceDiv.Style.Add("font-size", "20px");
                priceDiv.Style.Add("font-weight", "bold");
                priceDiv.Style.Add("color", "#d32f2f");
                priceDiv.Style.Add("margin-bottom", "15px");
                priceDiv.InnerText = $"{game.PricePerDay:F2} ₽/день";
                card.Controls.Add(priceDiv);

                // Кнопка "Арендовать"
                HtmlButton btn = new HtmlButton();
                btn.InnerText = "Арендовать";
                btn.Style.Add("width", "100%");
                btn.Style.Add("padding", "10px");
                btn.Style.Add("background", "#789477");
                btn.Style.Add("color", "white");
                btn.Style.Add("border", "none");
                btn.Style.Add("border-radius", "4px");
                btn.Style.Add("cursor", "pointer");
                btn.Style.Add("font-weight", "bold");
                btn.Attributes["type"] = "button";
                btn.Attributes["onclick"] = $"addToCart({game.GameId}); return false;";
                card.Controls.Add(btn);

                gamesContainer.Controls.Add(card);
            }
        }

        private void AddToCart(int gameId)
        {
            // Получаем или создаём корзину в сессии
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
            }

            // Проверяем, есть ли уже такая игра в корзине
            CartItem existingItem = cart.Find(x => x.GameId == gameId);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem { GameId = gameId, Quantity = 1 });
            }

            Session["Cart"] = cart;
        }
    }
}