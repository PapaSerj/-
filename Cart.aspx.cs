using System;
using System.Collections.Generic;
using System.Web.UI.HtmlControls;

namespace Prokat_Nastolnix_Game
{
    public partial class Cart : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Проверяем авторизацию
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Обработка AJAX запроса для расчёта цены
            string action = Request.QueryString["action"];
            if (action == "calcPrice")
            {
                int days = int.Parse(Request.QueryString["days"]);
                decimal total = CalculateTotal(days);
                Response.Write(total.ToString("F2"));
                Response.End();
                return;
            }

            if (!IsPostBack)
            {
                LoadCart();
                SetDefaultDates();
            }
        }

        private void LoadCart()
        {
            // Получаем корзину из сессии
            List<CartItem> cart = Session["Cart"] as List<CartItem>;

            if (cart == null || cart.Count == 0)
            {
                emptyCart.Visible = true;
                cartContent.Visible = false;
                return;
            }

            emptyCart.Visible = false;
            cartContent.Visible = true;

            // Создаём таблицу с элементами
            HtmlTable table = new HtmlTable();
            table.Style.Add("width", "100%");
            table.Style.Add("border-collapse", "collapse");
            table.Style.Add("margin-bottom", "30px");

            // Добавляем заголовок
            HtmlTableRow headerRow = new HtmlTableRow();
            headerRow.Style.Add("background", "#f5f5f5");
            headerRow.Style.Add("border-bottom", "2px solid #789477");

            HtmlTableCell hName = new HtmlTableCell("th");
            hName.InnerText = "Игра";
            hName.Style.Add("padding", "12px");
            hName.Style.Add("text-align", "left");
            hName.Style.Add("color", "#789477");
            headerRow.Cells.Add(hName);

            HtmlTableCell hQty = new HtmlTableCell("th");
            hQty.InnerText = "Кол-во";
            hQty.Style.Add("padding", "12px");
            hQty.Style.Add("text-align", "center");
            hQty.Style.Add("color", "#789477");
            headerRow.Cells.Add(hQty);

            HtmlTableCell hPrice = new HtmlTableCell("th");
            hPrice.InnerText = "Цена/день";
            hPrice.Style.Add("padding", "12px");
            hPrice.Style.Add("text-align", "right");
            hPrice.Style.Add("color", "#789477");
            headerRow.Cells.Add(hPrice);

            HtmlTableCell hAction = new HtmlTableCell("th");
            hAction.InnerText = "Действие";
            hAction.Style.Add("padding", "12px");
            hAction.Style.Add("text-align", "center");
            hAction.Style.Add("color", "#789477");
            headerRow.Cells.Add(hAction);

            table.Rows.Add(headerRow);

            // Добавляем строки с товарами
            foreach (var item in cart)
            {
                Game game = DatabaseHelper.GetGameById(item.GameId);
                if (game != null)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    row.Style.Add("border-bottom", "1px solid #ddd");

                    HtmlTableCell cellName = new HtmlTableCell();
                    cellName.InnerText = game.GameName;
                    cellName.Style.Add("padding", "12px");
                    row.Cells.Add(cellName);

                    HtmlTableCell cellQty = new HtmlTableCell();
                    cellQty.InnerText = item.Quantity.ToString();
                    cellQty.Align = "center";
                    cellQty.Style.Add("padding", "12px");
                    row.Cells.Add(cellQty);

                    HtmlTableCell cellPrice = new HtmlTableCell();
                    cellPrice.InnerText = $"{game.PricePerDay:F2} ₽";
                    cellPrice.Align = "right";
                    cellPrice.Style.Add("padding", "12px");
                    row.Cells.Add(cellPrice);

                    HtmlTableCell cellAction = new HtmlTableCell();
                    cellAction.InnerHtml = $"<a href='Cart.aspx?remove={item.GameId}' style='color: #d32f2f; text-decoration: none;'>✕ Удалить</a>";
                    cellAction.Align = "center";
                    cellAction.Style.Add("padding", "12px");
                    row.Cells.Add(cellAction);

                    table.Rows.Add(row);
                }
            }

            // Добавляем таблицу в контейнер
            cartItems.Controls.Add(table);

            // Проверяем параметр remove
            string removeId = Request.QueryString["remove"];
            if (!string.IsNullOrEmpty(removeId) && int.TryParse(removeId, out int gameId))
            {
                RemoveFromCart(gameId);
                Response.Redirect("Cart.aspx");
            }
        }

        private void SetDefaultDates()
        {
            txtRentalDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtReturnDate.Text = DateTime.Now.AddDays(3).ToString("yyyy-MM-dd");
        }

        private decimal CalculateTotal(int days)
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null) return 0;

            decimal total = 0;
            foreach (var item in cart)
            {
                Game game = DatabaseHelper.GetGameById(item.GameId);
                if (game != null)
                {
                    total += game.PricePerDay * item.Quantity * days;
                }
            }

            return total;
        }

        protected void BtnCheckout_Click(object sender, EventArgs e)
        {
            // Валидация дат
            if (!DateTime.TryParse(txtRentalDate.Text, out DateTime rentalDate) ||
                !DateTime.TryParse(txtReturnDate.Text, out DateTime returnDate))
            {
                ShowMessage("Пожалуйста, выберите корректные даты", "error");
                return;
            }

            if (returnDate <= rentalDate)
            {
                ShowMessage("Дата возврата должна быть позже даты начала", "error");
                return;
            }

            // Получаем корзину
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                ShowMessage("Корзина пуста", "error");
                return;
            }

            // Расчитываем количество дней
            int days = (int)Math.Ceiling((returnDate - rentalDate).TotalDays);
            decimal totalCost = CalculateTotal(days);

            // Создаём элементы аренды
            List<RentalItem> rentalItems = new List<RentalItem>();
            foreach (var item in cart)
            {
                Game game = DatabaseHelper.GetGameById(item.GameId);
                if (game != null)
                {
                    rentalItems.Add(new RentalItem
                    {
                        GameId = item.GameId,
                        Quantity = item.Quantity,
                        PricePerDay = game.PricePerDay
                    });
                }
            }

            // Создаём заказ
            int userId = (int)Session["UserId"];
            int rentalId = DatabaseHelper.CreateRental(userId, rentalDate, returnDate, totalCost, rentalItems);

            if (rentalId > 0)
            {
                // Очищаем корзину
                Session["Cart"] = null;
                Response.Redirect($"MyRentals.aspx?newOrder={rentalId}");
            }
            else
            {
                ShowMessage("Ошибка при оформлении заказа", "error");
            }
        }

        private void RemoveFromCart(int gameId)
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart != null)
            {
                cart.RemoveAll(x => x.GameId == gameId);
                if (cart.Count == 0)
                {
                    Session["Cart"] = null;
                }
                else
                {
                    Session["Cart"] = cart;
                }
            }
        }

        private void ShowMessage(string message, string type)
        {
            messagePanel.Visible = true;
            string color = type == "error" ? "#d32f2f" : "#388e3c";
            string bgColor = type == "error" ? "#ffebee" : "#e8f5e9";
            messageLabel.Text = $"<div style='color: {color}; padding: 10px; background: {bgColor}; border-radius: 4px; margin-bottom: 15px;'>{message}</div>";
        }
    }

    /// <summary>
    /// Класс для элемента в корзине
    /// </summary>
    public class CartItem
    {
        public int GameId { get; set; }
        public int Quantity { get; set; }
    }
}