
using System;
using System.Configuration;
using System.Web.UI;
using Npgsql;

namespace Prokat_Nastolnix_Game
{
    public partial class DbTest : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TestConnection();
            }
        }

        private void TestConnection()
        {
            try
            {
                string connectionString =
                    ConfigurationManager
                    .ConnectionStrings["BoardGamesConnection"]
                    .ConnectionString;

                using (NpgsqlConnection connection =
                    new NpgsqlConnection(connectionString))
                {
                    connection.Open();

                    string sql =
                        "SELECT current_database(), " +
                        "current_setting('server_encoding')";

                    using (NpgsqlCommand command =
                        new NpgsqlCommand(sql, connection))
                    {
                        using (NpgsqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string databaseName =
                                    reader.GetString(0);

                                string encoding =
                                    reader.GetString(1);

                                lblResult.Text =
                                    "Подключение успешно!<br/>" +
                                    "База данных: " + databaseName +
                                    "<br/>Кодировка: " + encoding;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblResult.Text =
                    "Ошибка подключения: " + ex.Message;
            }
        }
    }
}
