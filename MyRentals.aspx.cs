using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace Prokat_Nastolnix_Game
{
    public partial class MyRentals : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Проверяем авторизацию
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadRentals();

                // Показываем сообщение об успешном заказе
                string newOrder = Request.QueryString["newOrder"];
                if (!string.IsNullOrEmpty(newOrder))
                {
                    successMessage.Visible = true;
                }
            }
        }

        private void LoadRentals()
        {
            int userId = (int)Session["UserId"];
            List<Rental> rentals = DatabaseHelper.GetUserRentals(userId);

            if (rentals.Count == 0)
            {
                emptyRentals.Visible = true;
                rentalsContent.Visible = false;
                return;
            }

            emptyRentals.Visible = false;
            rentalsContent.Visible = true;

            foreach (var rental in rentals)
            {
                // Контейнер для каждой аренды
                HtmlGenericControl rentalCard = new HtmlGenericControl("div");
                rentalCard.Style.Add("background", "white");
                rentalCard.Style.Add("padding", "20px");
                rentalCard.Style.Add("margin-bottom", "20px");
                rentalCard.Style.Add("border-radius", "8px");
                rentalCard.Style.Add("border-left", "4px solid #789477");
                rentalCard.Style.Add("box-shadow", "0 2px 4px rgba(0,0,0,0.1)");

                // Заголовок
                HtmlGenericControl header = new HtmlGenericControl("div");
                header.Style.Add("margin-bottom", "15px");
                header.InnerHtml = $"<div style='display: flex; justify-content: space-between; align-items: center;'>" +
                    $"<div><strong style='font-size: 16px; color: #789477;'>Аренда #{rental.RentalId}</strong>" +
                    $"<div style='color: #666; font-size: 14px;'>{rental.RentalDate:dd.MM.yyyy} — {rental.PlannedReturnDate:dd.MM.yyyy}</div></div>" +
                    $"<div style='background: {(rental.Status == "Активна" ? "#e8f5e9" : "#fff3e0")}; color: {(rental.Status == "Активна" ? "#388e3c" : "#e65100")}; padding: 8px 12px; border-radius: 4px; font-weight: bold;'>{rental.Status}</div>" +
                    $"</div>";
                rentalCard.Controls.Add(header);

                // Элементы аренды
                List<RentalItemDetail> items = DatabaseHelper.GetRentalItems(rental.RentalId);

                HtmlTable itemsTable = new HtmlTable();
                itemsTable.Style.Add("width", "100%");
                itemsTable.Style.Add("border-collapse", "collapse");
                itemsTable.Style.Add("margin-bottom", "15px");

                HtmlTableRow headerRow = new HtmlTableRow();
                headerRow.Style.Add("background", "#f5f5f5");
                headerRow.Style.Add("border-bottom", "1px solid #ddd");

                HtmlTableCell hGameName = new HtmlTableCell();
                hGameName.InnerText = "Игра";
                hGameName.Style.Add("padding", "10px");
                hGameName.Style.Add("text-align", "left");
                headerRow.Cells.Add(hGameName);

                HtmlTableCell hQty = new HtmlTableCell();
                hQty.InnerText = "Кол-во";
                hQty.Style.Add("padding", "10px");
                hQty.Style.Add("text-align", "center");
                headerRow.Cells.Add(hQty);

                HtmlTableCell hPrice = new HtmlTableCell();
                hPrice.InnerText = "Цена/день";
                hPrice.Style.Add("padding", "10px");
                hPrice.Style.Add("text-align", "right");
                headerRow.Cells.Add(hPrice);

                itemsTable.Rows.Add(headerRow);

                foreach (var item in items)
                {
                    HtmlTableRow row = new HtmlTableRow();
                    row.Style.Add("border-bottom", "1px solid #eee");

                    HtmlTableCell cellGame = new HtmlTableCell();
                    cellGame.InnerText = item.GameName;
                    cellGame.Style.Add("padding", "10px");
                    row.Cells.Add(cellGame);

                    HtmlTableCell cellQty = new HtmlTableCell();
                    cellQty.InnerText = item.Quantity.ToString();
                    cellQty.Align = "center";
                    cellQty.Style.Add("padding", "10px");
                    row.Cells.Add(cellQty);

                    HtmlTableCell cellPrice = new HtmlTableCell();
                    cellPrice.InnerText = $"{item.PricePerDay:F2} ₽";
                    cellPrice.Align = "right";
                    cellPrice.Style.Add("padding", "10px");
                    row.Cells.Add(cellPrice);

                    itemsTable.Rows.Add(row);
                }

                rentalCard.Controls.Add(itemsTable);

                // Итоговая сумма
                HtmlGenericControl totalDiv = new HtmlGenericControl("div");
                totalDiv.Style.Add("text-align", "right");
                totalDiv.Style.Add("font-size", "18px");
                totalDiv.Style.Add("font-weight", "bold");
                totalDiv.Style.Add("color", "#d32f2f");
                totalDiv.InnerText = $"Сумма: {rental.TotalCost:F2} ₽";
                rentalCard.Controls.Add(totalDiv);

                rentalsList.Controls.Add(rentalCard);
            }
        }
    }
}