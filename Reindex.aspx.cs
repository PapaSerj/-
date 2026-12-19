using System;
using System.Web.UI.HtmlControls;
using Npgsql;

namespace Prokat_Nastolnix_Game
{
    public partial class Reindex : System.Web.UI.Page
    {
        private string connString = "Host=localhost;Port=5432;Database=boardgames_rental_db;Username=postgres;Password=sophiesophie;Client Encoding=UTF8;";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnReindex_Click(object sender, EventArgs e)
        {
            try
            {
                AddMessage("⏳ Начинаем переиндексацию...", "info");

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    AddMessage("✓ Подключение к БД успешно", "success");

                    // Очищаем данные в правильном порядке (с учётом внешних ключей)
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "TRUNCATE TABLE rental_items CASCADE; TRUNCATE TABLE rentals CASCADE; TRUNCATE TABLE games CASCADE; TRUNCATE TABLE categories CASCADE; TRUNCATE TABLE users CASCADE;";
                        cmd.ExecuteNonQuery();
                        AddMessage("✓ Таблицы очищены", "success");
                    }

                    // Вставляем категории
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO categories (category_name, description) VALUES (@name, @desc)";
                        var paramName = cmd.CreateParameter();
                        var paramDesc = cmd.CreateParameter();
                        paramName.ParameterName = "@name";
                        paramDesc.ParameterName = "@desc";
                        cmd.Parameters.Add(paramName);
                        cmd.Parameters.Add(paramDesc);

                        var categories = new[]
                        {
                            new { name = "Стратегические", desc = "Игры, требующие планирования и тактики" },
                            new { name = "Семейные", desc = "Настольные игры для семейного досуга" },
                            new { name = "Карточные", desc = "Игры с использованием игровых карт" },
                            new { name = "Кооперативные", desc = "Игры, в которых участники работают вместе" },
                            new { name = "Для вечеринок", desc = "Игры для больших компаний" }
                        };

                        foreach (var cat in categories)
                        {
                            paramName.Value = cat.name;
                            paramDesc.Value = cat.desc;
                            cmd.ExecuteNonQuery();
                        }

                        AddMessage($"✓ Вставлено категорий: {categories.Length}", "success");
                    }

                    // Вставляем игры
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            INSERT INTO games (game_name, category_id, description, min_players, max_players, age_limit, duration_minutes, price_per_day, quantity_total, quantity_available) 
                            VALUES (@name, @cat_id, @desc, @min_p, @max_p, @age, @duration, @price, @qty_total, @qty_avail)";

                        var games = new[]
                        {
                            new { name = "Монополия", cat_id = 2, desc = "Экономическая настольная игра о покупке недвижимости.", min_p = 2, max_p = 6, age = 8, duration = 120, price = 250.00m, qty = 5 },
                            new { name = "Манчкин", cat_id = 3, desc = "Карточная игра с юмористическими элементами фэнтези.", min_p = 3, max_p = 6, age = 12, duration = 90, price = 200.00m, qty = 4 },
                            new { name = "Каркассон", cat_id = 1, desc = "Стратегическая игра по созданию средневекового ландшафта.", min_p = 2, max_p = 5, age = 7, duration = 45, price = 180.00m, qty = 3 },
                            new { name = "Имаджинариум", cat_id = 2, desc = "Ассоциативная игра с необычными иллюстрациями.", min_p = 4, max_p = 7, age = 8, duration = 60, price = 220.00m, qty = 4 },
                            new { name = "Пандемия", cat_id = 4, desc = "Кооперативная игра по борьбе с распространением болезней.", min_p = 2, max_p = 4, age = 8, duration = 60, price = 300.00m, qty = 2 }
                        };

                        foreach (var game in games)
                        {
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@name", game.name);
                            cmd.Parameters.AddWithValue("@cat_id", game.cat_id);
                            cmd.Parameters.AddWithValue("@desc", game.desc);
                            cmd.Parameters.AddWithValue("@min_p", game.min_p);
                            cmd.Parameters.AddWithValue("@max_p", game.max_p);
                            cmd.Parameters.AddWithValue("@age", game.age);
                            cmd.Parameters.AddWithValue("@duration", game.duration);
                            cmd.Parameters.AddWithValue("@price", game.price);
                            cmd.Parameters.AddWithValue("@qty_total", game.qty);
                            cmd.Parameters.AddWithValue("@qty_avail", game.qty);
                            cmd.ExecuteNonQuery();
                        }

                        AddMessage($"✓ Вставлено игр: {games.Length}", "success");
                    }

                    // Проверяем данные
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM categories";
                        int catCount = (int)cmd.ExecuteScalar();

                        cmd.CommandText = "SELECT COUNT(*) FROM games";
                        int gameCount = (int)cmd.ExecuteScalar();

                        AddMessage($"✓ Итого в БД: {catCount} категорий, {gameCount} игр", "success");
                    }

                    AddMessage("✓ ✓ ✓ ПЕРЕИНДЕКСАЦИЯ ЗАВЕРШЕНА! ✓ ✓ ✓", "success");
                    AddMessage("Теперь вернись на главную страницу и обнови её (F5).", "info");
                }
            }
            catch (Exception ex)
            {
                AddMessage($"❌ ОШИБКА: {ex.Message}", "error");
                AddMessage($"Деталь: {ex.InnerException?.Message}", "error");
            }
        }

        private void AddMessage(string text, string type)
        {
            var msg = new HtmlGenericControl("div");
            msg.Attributes["class"] = $"message {type}";
            msg.InnerText = text;
            messages.Controls.Add(msg);
        }
    }
}