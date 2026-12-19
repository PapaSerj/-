using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;
using Npgsql;

namespace Prokat_Nastolnix_Game
{
    public partial class Debug : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TestDatabase();
            }
        }

        private void TestDatabase()
        {
            string result = "";

            try
            {
                // Проверка строки подключения
                string connStr = ConfigurationManager.ConnectionStrings["BoardGamesConnection"].ConnectionString;
                result += "<p class='info'><strong>✓ Строка подключения найдена:</strong></p>";
                result += $"<pre>{connStr}</pre>";

                // Прямое подключение и проверка
                using (NpgsqlConnection connection = new NpgsqlConnection(connStr))
                {
                    connection.Open();
                    result += "<p class='success'>✓ Подключение к БД успешно</p>";

                    // Текущая БД
                    using (NpgsqlCommand cmd = new NpgsqlCommand("SELECT current_database();", connection))
                    {
                        string dbName = cmd.ExecuteScalar().ToString();
                        result += $"<p class='info'>📊 Текущая БД: <strong>{dbName}</strong></p>";
                    }

                    // Список таблиц
                    result += "<p class='info'><strong>Таблицы в БД:</strong></p>";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(
                        "SELECT table_name FROM information_schema.tables WHERE table_schema='public' ORDER BY table_name;",
                        connection))
                    {
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            int tableCount = 0;
                            while (reader.Read())
                            {
                                result += $"<p>- {reader["table_name"]}</p>";
                                tableCount++;
                            }
                            result += $"<p class='info'>Всего таблиц: {tableCount}</p>";
                        }
                    }

                    // Количество строк в каждой таблице
                    result += "<p class='info'><strong>Данные в таблицах:</strong></p>";
                    string[] tables = { "categories", "games", "users", "rentals", "rental_items" };
                    foreach (string table in tables)
                    {
                        try
                        {
                            using (NpgsqlCommand cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM {table};", connection))
                            {
                                int count = (int)cmd.ExecuteScalar();
                                result += $"<p>- {table}: {count} строк</p>";
                            }
                        }
                        catch (Exception ex)
                        {
                            result += $"<p class='error'>- {table}: Ошибка - {ex.Message}</p>";
                        }
                    }

                    // Прямой запрос категорий
                    result += "<p class='info'><strong>Запрос категорий напрямую:</strong></p>";
                    string sqlCategories = "SELECT category_id, category_name FROM categories ORDER BY category_name;";
                    result += $"<pre>{sqlCategories}</pre>";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sqlCategories, connection))
                    {
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            int count = 0;
                            while (reader.Read())
                            {
                                result += $"<p>✓ {reader["category_id"]} - {reader["category_name"]}</p>";
                                count++;
                            }
                            result += $"<p class='success'>Получено {count} категорий</p>";
                        }
                    }

                    // Прямой запрос игр
                    result += "<p class='info'><strong>Запрос игр напрямую:</strong></p>";
                    string sqlGames = "SELECT game_id, game_name, price_per_day FROM games ORDER BY game_name;";
                    result += $"<pre>{sqlGames}</pre>";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sqlGames, connection))
                    {
                        using (NpgsqlDataReader reader = cmd.ExecuteReader())
                        {
                            int count = 0;
                            while (reader.Read())
                            {
                                result += $"<p>✓ {reader["game_id"]} - {reader["game_name"]} ({reader["price_per_day"]} ₽)</p>";
                                count++;
                            }
                            result += $"<p class='success'>Получено {count} игр</p>";
                        }
                    }

                    // Теперь пробуем через DatabaseHelper
                    result += "<p class='info'><strong>Запрос через DatabaseHelper:</strong></p>";
                    List<Category> categories = DatabaseHelper.GetAllCategories();
                    result += $"<p>DatabaseHelper.GetAllCategories(): {categories.Count} категорий</p>";

                    List<Game> games = DatabaseHelper.GetAllGames();
                    result += $"<p>DatabaseHelper.GetAllGames(): {games.Count} игр</p>";
                }
            }
            catch (Exception ex)
            {
                result += $"<p class='error'><strong>❌ ОШИБКА:</strong></p>";
                result += $"<pre>{ex.Message}\n\n{ex.StackTrace}</pre>";
            }

            lblResult.Text = result;
        }
    }
}