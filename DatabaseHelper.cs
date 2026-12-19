using System;
using System.Collections.Generic;
using System.Configuration;
using Npgsql;

namespace Prokat_Nastolnix_Game
{
    /// <summary>
    /// Класс для работы с базой данных PostgreSQL
    /// </summary>
    public class DatabaseHelper
    {
        private static string GetConnectionString()
        {
            return ConfigurationManager
                .ConnectionStrings["BoardGamesConnection"]
                .ConnectionString;
        }

        /// <summary>
        /// Получить все категории игр
        /// </summary>
        public static List<Category> GetAllCategories()
        {
            var categories = new List<Category>();

            try
            {
                using (NpgsqlConnection connection =
                    new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT category_id, category_name, description
                        FROM categories
                        ORDER BY category_name ASC
                    ";

                    using (NpgsqlCommand command =
                        new NpgsqlCommand(sql, connection))
                    {
                        using (NpgsqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                categories.Add(new Category
                                {
                                    CategoryId = (int)reader["category_id"],
                                    CategoryName = reader["category_name"].ToString(),
                                    Description = reader["description"] != DBNull.Value
                                        ? reader["description"].ToString()
                                        : ""
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении категорий: {ex.Message}");
            }

            return categories;
        }

        /// <summary>
        /// Получить все настольные игры
        /// </summary>
        public static List<Game> GetAllGames()
        {
            var games = new List<Game>();

            try
            {
                using (NpgsqlConnection connection =
                    new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT 
                            g.game_id,
                            g.game_name,
                            g.category_id,
                            c.category_name,
                            g.description,
                            g.min_players,
                            g.max_players,
                            g.age_limit,
                            g.duration_minutes,
                            g.price_per_day,
                            g.quantity_total,
                            g.quantity_available
                        FROM games g
                        JOIN categories c ON g.category_id = c.category_id
                        ORDER BY g.game_name ASC
                    ";

                    using (NpgsqlCommand command =
                        new NpgsqlCommand(sql, connection))
                    {
                        using (NpgsqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                games.Add(new Game
                                {
                                    GameId = (int)reader["game_id"],
                                    GameName = reader["game_name"].ToString(),
                                    CategoryId = (int)reader["category_id"],
                                    CategoryName = reader["category_name"].ToString(),
                                    Description = reader["description"] != DBNull.Value
                                        ? reader["description"].ToString()
                                        : "",
                                    MinPlayers = (int)reader["min_players"],
                                    MaxPlayers = (int)reader["max_players"],
                                    AgeLimit = (int)reader["age_limit"],
                                    DurationMinutes = (int)reader["duration_minutes"],
                                    PricePerDay = (decimal)reader["price_per_day"],
                                    QuantityTotal = (int)reader["quantity_total"],
                                    QuantityAvailable = (int)reader["quantity_available"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении игр: {ex.Message}");
            }

            return games;
        }

        /// <summary>
        /// Получить игру по ID
        /// </summary>
        public static Game GetGameById(int gameId)
        {
            Game game = null;

            try
            {
                using (NpgsqlConnection connection =
                    new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT 
                            g.game_id,
                            g.game_name,
                            g.category_id,
                            c.category_name,
                            g.description,
                            g.min_players,
                            g.max_players,
                            g.age_limit,
                            g.duration_minutes,
                            g.price_per_day,
                            g.quantity_total,
                            g.quantity_available
                        FROM games g
                        JOIN categories c ON g.category_id = c.category_id
                        WHERE g.game_id = @GameId
                    ";

                    using (NpgsqlCommand command =
                        new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@GameId", gameId);

                        using (NpgsqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                game = new Game
                                {
                                    GameId = (int)reader["game_id"],
                                    GameName = reader["game_name"].ToString(),
                                    CategoryId = (int)reader["category_id"],
                                    CategoryName = reader["category_name"].ToString(),
                                    Description = reader["description"] != DBNull.Value
                                        ? reader["description"].ToString()
                                        : "",
                                    MinPlayers = (int)reader["min_players"],
                                    MaxPlayers = (int)reader["max_players"],
                                    AgeLimit = (int)reader["age_limit"],
                                    DurationMinutes = (int)reader["duration_minutes"],
                                    PricePerDay = (decimal)reader["price_per_day"],
                                    QuantityTotal = (int)reader["quantity_total"],
                                    QuantityAvailable = (int)reader["quantity_available"]
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении игры: {ex.Message}");
            }

            return game;
        }

        /// <summary>
        /// Хешировать пароль
        /// </summary>
        private static string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        /// <summary>
        /// Создать нового пользователя
        /// </summary>
        public static bool CreateUser(string fullName, string email, string password, string role = "client")
        {
            try
            {
                if (CheckUserExists(email))
                {
                    System.Diagnostics.Debug.WriteLine("Пользователь с таким email уже существует");
                    return false;
                }

                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO users (full_name, email, password_hash, role, created_at)
                        VALUES (@FullName, @Email, @PasswordHash, @Role, CURRENT_TIMESTAMP)
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
                        command.Parameters.AddWithValue("@Role", role);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при создании пользователя: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Проверить, существует ли пользователь с таким email
        /// </summary>
        public static bool CheckUserExists(string email)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = "SELECT COUNT(*) FROM users WHERE email = @Email";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при проверке email: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Получить пользователя по email и пароль
        /// </summary>
        public static User GetUserByEmailAndPassword(string email, string password)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT user_id, full_name, email, role
                        FROM users
                        WHERE email = @Email AND password_hash = @PasswordHash
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@PasswordHash", HashPassword(password));

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserId = (int)reader["user_id"],
                                    FullName = reader["full_name"].ToString(),
                                    Email = reader["email"].ToString(),
                                    Role = reader["role"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении пользователя: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Получить пользователя по ID
        /// </summary>
        public static User GetUserById(int userId)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT user_id, full_name, email, role
                        FROM users
                        WHERE user_id = @UserId
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserId = (int)reader["user_id"],
                                    FullName = reader["full_name"].ToString(),
                                    Email = reader["email"].ToString(),
                                    Role = reader["role"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении пользователя: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        public static List<User> GetAllUsers()
        {
            var users = new List<User>();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT user_id, full_name, email, role
                        FROM users
                        ORDER BY created_at DESC
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                users.Add(new User
                                {
                                    UserId = (int)reader["user_id"],
                                    FullName = reader["full_name"].ToString(),
                                    Email = reader["email"].ToString(),
                                    Role = reader["role"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении пользователей: {ex.Message}");
            }

            return users;
        }

        /// <summary>
        /// Обновить пользователя
        /// </summary>
        public static bool UpdateUser(int userId, string fullName, string email)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        UPDATE users 
                        SET full_name = @FullName, email = @Email 
                        WHERE user_id = @UserId
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Email", email);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при обновлении пользователя: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Удалить пользователя (с удалением связанных записей)
        /// </summary>
        public static bool DeleteUser(int userId)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    using (NpgsqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Удалить элементы аренды для аренд этого пользователя
                            string deleteRentalItems = @"
                        DELETE FROM rental_items 
                        WHERE rental_id IN (
                            SELECT rental_id FROM rentals WHERE user_id = @UserId
                        )
                    ";

                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteRentalItems, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserId", userId);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Удалить аренды пользователя
                            string deleteRentals = @"
                        DELETE FROM rentals 
                        WHERE user_id = @UserId
                    ";

                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteRentals, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserId", userId);
                                cmd.ExecuteNonQuery();
                            }

                            // 3. Удалить самого пользователя
                            string deleteUser = @"
                        DELETE FROM users 
                        WHERE user_id = @UserId
                    ";

                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteUser, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserId", userId);
                                int affected = cmd.ExecuteNonQuery();

                                if (affected == 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            System.Diagnostics.Debug.WriteLine($"Ошибка при удалении пользователя: {ex.Message}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка подключения при удалении пользователя: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Получить все аренды пользователя
        /// </summary>
        public static List<Rental> GetUserRentals(int userId)
        {
            var rentals = new List<Rental>();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT rental_id, rental_date, planned_return_date, actual_return_date, status, total_cost
                        FROM rentals
                        WHERE user_id = @UserId
                        ORDER BY rental_date DESC
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                rentals.Add(new Rental
                                {
                                    RentalId = (int)reader["rental_id"],
                                    RentalDate = (DateTime)reader["rental_date"],
                                    PlannedReturnDate = (DateTime)reader["planned_return_date"],
                                    ActualReturnDate = reader["actual_return_date"] != DBNull.Value
                                        ? (DateTime)reader["actual_return_date"]
                                        : (DateTime?)null,
                                    Status = reader["status"].ToString(),
                                    TotalCost = (decimal)reader["total_cost"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении арендованных игр: {ex.Message}");
            }

            return rentals;
        }

        /// <summary>
        /// Получить элементы конкретной аренды
        /// </summary>
        public static List<RentalItemDetail> GetRentalItems(int rentalId)
        {
            var items = new List<RentalItemDetail>();

            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        SELECT ri.rental_item_id, ri.game_id, g.game_name, ri.quantity, ri.price_per_day
                        FROM rental_items ri
                        JOIN games g ON ri.game_id = g.game_id
                        WHERE ri.rental_id = @RentalId
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@RentalId", rentalId);

                        using (NpgsqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new RentalItemDetail
                                {
                                    RentalItemId = (int)reader["rental_item_id"],
                                    GameId = (int)reader["game_id"],
                                    GameName = reader["game_name"].ToString(),
                                    Quantity = (int)reader["quantity"],
                                    PricePerDay = (decimal)reader["price_per_day"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при получении элементов аренды: {ex.Message}");
            }

            return items;
        }

        /// <summary>
        /// Создать новую аренду
        /// </summary>
        public static int CreateRental(int userId, DateTime rentalDate, DateTime plannedReturnDate, decimal totalCost, List<RentalItem> items)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    using (NpgsqlTransaction transaction = connection.BeginTransaction())
                    {
                        string sql = @"
                            INSERT INTO rentals (user_id, rental_date, planned_return_date, status, total_cost, created_at)
                            VALUES (@UserId, @RentalDate, @PlannedReturnDate, 'Активна', @TotalCost, CURRENT_TIMESTAMP)
                            RETURNING rental_id
                        ";

                        int rentalId = 0;

                        using (NpgsqlCommand command = new NpgsqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserId", userId);
                            command.Parameters.AddWithValue("@RentalDate", rentalDate);
                            command.Parameters.AddWithValue("@PlannedReturnDate", plannedReturnDate);
                            command.Parameters.AddWithValue("@TotalCost", totalCost);

                            rentalId = (int)command.ExecuteScalar();
                        }

                        foreach (var item in items)
                        {
                            string itemSql = @"
                                INSERT INTO rental_items (rental_id, game_id, quantity, price_per_day)
                                VALUES (@RentalId, @GameId, @Quantity, @PricePerDay)
                            ";

                            using (NpgsqlCommand command = new NpgsqlCommand(itemSql, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@RentalId", rentalId);
                                command.Parameters.AddWithValue("@GameId", item.GameId);
                                command.Parameters.AddWithValue("@Quantity", item.Quantity);
                                command.Parameters.AddWithValue("@PricePerDay", item.PricePerDay);

                                command.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return rentalId;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при создании аренды: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// Вернуть игру (закрыть аренду)
        /// </summary>
        public static bool ReturnRental(int rentalId, DateTime actualReturnDate, decimal totalCost)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        UPDATE rentals 
                        SET status = 'Возвращена', actual_return_date = @ActualReturnDate, total_cost = @TotalCost
                        WHERE rental_id = @RentalId AND status = 'Активна'
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@RentalId", rentalId);
                        command.Parameters.AddWithValue("@ActualReturnDate", actualReturnDate);
                        command.Parameters.AddWithValue("@TotalCost", totalCost);

                        int affected = command.ExecuteNonQuery();
                        return affected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при возврате аренды: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Получить все игры для админа
        /// </summary>
        public static List<Game> GetAllGamesForAdmin()
        {
            return GetAllGames();
        }

        /// <summary>
        /// Создать новую игру
        /// </summary>
        public static bool CreateGame(Game game)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO games (game_name, category_id, description, min_players, max_players, age_limit, duration_minutes, price_per_day, quantity_total, quantity_available)
                        VALUES (@GameName, @CategoryId, @Description, @MinPlayers, @MaxPlayers, @AgeLimit, @DurationMinutes, @PricePerDay, @QuantityTotal, @QuantityAvailable)
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@GameName", game.GameName);
                        command.Parameters.AddWithValue("@CategoryId", game.CategoryId);
                        command.Parameters.AddWithValue("@Description", game.Description ?? "");
                        command.Parameters.AddWithValue("@MinPlayers", game.MinPlayers);
                        command.Parameters.AddWithValue("@MaxPlayers", game.MaxPlayers);
                        command.Parameters.AddWithValue("@AgeLimit", game.AgeLimit);
                        command.Parameters.AddWithValue("@DurationMinutes", game.DurationMinutes);
                        command.Parameters.AddWithValue("@PricePerDay", game.PricePerDay);
                        command.Parameters.AddWithValue("@QuantityTotal", game.QuantityTotal);
                        command.Parameters.AddWithValue("@QuantityAvailable", game.QuantityAvailable);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при создании игры: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Обновить игру
        /// </summary>
        public static bool UpdateGame(Game game)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    string sql = @"
                        UPDATE games 
                        SET game_name = @GameName, category_id = @CategoryId, description = @Description,
                            min_players = @MinPlayers, max_players = @MaxPlayers, age_limit = @AgeLimit,
                            duration_minutes = @DurationMinutes, price_per_day = @PricePerDay,
                            quantity_total = @QuantityTotal, quantity_available = @QuantityAvailable
                        WHERE game_id = @GameId
                    ";

                    using (NpgsqlCommand command = new NpgsqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@GameId", game.GameId);
                        command.Parameters.AddWithValue("@GameName", game.GameName);
                        command.Parameters.AddWithValue("@CategoryId", game.CategoryId);
                        command.Parameters.AddWithValue("@Description", game.Description ?? "");
                        command.Parameters.AddWithValue("@MinPlayers", game.MinPlayers);
                        command.Parameters.AddWithValue("@MaxPlayers", game.MaxPlayers);
                        command.Parameters.AddWithValue("@AgeLimit", game.AgeLimit);
                        command.Parameters.AddWithValue("@DurationMinutes", game.DurationMinutes);
                        command.Parameters.AddWithValue("@PricePerDay", game.PricePerDay);
                        command.Parameters.AddWithValue("@QuantityTotal", game.QuantityTotal);
                        command.Parameters.AddWithValue("@QuantityAvailable", game.QuantityAvailable);

                        command.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при обновлении игры: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Удалить игру (с удалением связанных записей)
        /// </summary>
        public static bool DeleteGame(int gameId)
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();

                    using (NpgsqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Удалить элементы аренды для этой игры
                            string deletRentalItems = @"
                        DELETE FROM rental_items 
                        WHERE game_id = @GameId
                    ";

                            using (NpgsqlCommand cmd = new NpgsqlCommand(deletRentalItems, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@GameId", gameId);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Удалить саму игру
                            string deleteGame = @"
                        DELETE FROM games 
                        WHERE game_id = @GameId
                    ";

                            using (NpgsqlCommand cmd = new NpgsqlCommand(deleteGame, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@GameId", gameId);
                                int affected = cmd.ExecuteNonQuery();

                                if (affected == 0)
                                {
                                    transaction.Rollback();
                                    return false;
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            System.Diagnostics.Debug.WriteLine($"Ошибка при удалении игры: {ex.Message}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка подключения при удалении игры: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>
    /// Класс для категории игры
    /// </summary>
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Класс для настольной игры
    /// </summary>
    public class Game
    {
        public int GameId { get; set; }
        public string GameName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }
        public int AgeLimit { get; set; }
        public int DurationMinutes { get; set; }
        public decimal PricePerDay { get; set; }
        public int QuantityTotal { get; set; }
        public int QuantityAvailable { get; set; }
    }

    /// <summary>
    /// Класс для пользователя
    /// </summary>
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    /// <summary>
    /// Класс для элемента аренды при создании
    /// </summary>
    public class RentalItem
    {
        public int GameId { get; set; }
        public int Quantity { get; set; }
        public decimal PricePerDay { get; set; }
    }

    /// <summary>
    /// Класс для аренды
    /// </summary>
    public class Rental
    {
        public int RentalId { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime PlannedReturnDate { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public string Status { get; set; }
        public decimal TotalCost { get; set; }
    }

    /// <summary>
    /// Класс для элемента аренды с деталями
    /// </summary>
    public class RentalItemDetail
    {
        public int RentalItemId { get; set; }
        public int GameId { get; set; }
        public string GameName { get; set; }
        public int Quantity { get; set; }
        public decimal PricePerDay { get; set; }
    }
}