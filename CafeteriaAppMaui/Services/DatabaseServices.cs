using CafeteriaAppMaui.Model;      // Ajusta a tu namespace real (Models, no Model)
using SQLite;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using System.Collections.Generic;
using CafeteriaAppMaui.Model;

namespace CafeteriaAppMaui.Services
{
    public static class DatabaseServices
    {
        private static SQLiteAsyncConnection? db;

        public static async Task Init()
        {
            if (db != null)
                return;

            var path = Path.Combine(FileSystem.AppDataDirectory, "cafeteria.db3");
            db = new SQLiteAsyncConnection(path);
            await db.CreateTableAsync<Productos>();
        }

        public static async Task<List<Productos>> GetProductosAsync()
        {
            await Init();
            return await db!.Table<Productos>().ToListAsync();
        }

        public static async Task AddProductosAsync(Productos producto)
        {
            await Init();
            await db!.InsertAsync(producto);
        }
    }
}
