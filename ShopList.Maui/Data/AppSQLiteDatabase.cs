using Microsoft.Data.Sqlite;
using ShopList.Maui.Data.Configuration;
using ShopList.Maui.Models;
using ShopList.Maui.Data.Configuration;

namespace ShopList.Maui.Data
{
    public static class AppSQLiteDatabase
    {
        //private readonly string _databasePath;

        /*public static AppSQLiteDatabase(string dbPath) //constructor
         {
          _databasePath = dbPath;
          InitializeDatabaseAsync();

         }*/

        public static async Task InitializeDatabaseAsync()
        {
            //CREAMOS LA BASE DE DATOS SI NO EXISTE 
            using var connection = new SqliteConnection($"Data Source = {Constants.DatabasePath}");
            await connection.OpenAsync();
            //CREAMOS LA TABLA
            using var command = connection.CreateCommand();
            command.CommandText
                = @"CREATE TABLE IF NOT EXISTS ShopListItems(
                    Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    Nombre NVARCHAR(64) NOT NULL,
                    Cantidad INTEGER NOT NULL DEFAULT 1,
                    Comprado INTEGER NOT NULL DEFAULT 0)";

            await command.ExecuteNonQueryAsync();
        }

        public static async Task<IEnumerable<ShopListItem>> GetAllAsync()
        {
            using var connection = new SqliteConnection($"Data Sours={Constants.DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText = @"SELECT * FROM ShoplistItems";
            var reader = await query.ExecuteReaderAsync();

            // Recuperamos los datos obtenidos de la base de datos
            var items = new List<ShopListItem>();
            while (await reader.ReadAsync())
            {
                var item = new ShopListItem
                {
                    Id = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    Cantidad = reader.GetInt32(2),
                    Comprado = reader.GetInt32(3) == 0 ? false : true,
                };
                items.Add(item);
            }
            return items;
        }
        public static async Task AddAsync(ShopListItem item)
        {
            using var connection = new SqliteConnection($"Data Source={Constants.DatabasePath}");
            await connection.OpenAsync();
            using var query = connection.CreateCommand();
            query.CommandText =
                @"INSERT INTO ShopListItems
                (Nombre, Cantidad, Comprado)
                VALUES($nombre, $cantidad, $comprado);";
            query.Parameters.AddWithValue("$nombre", item.Nombre);
            query.Parameters.AddWithValue("$cantidad", item.Cantidad);
            query.Parameters.AddWithValue("$comprado", item.Comprado);
            await query.ExecuteNonQueryAsync();
        }
    }
}



