using System.Data.Entity;

namespace Mouse.DataAccessLayer
{
    public static class DatabaseInitializer
    {

        /// <summary>
        /// Инициализирует базу данных с помощью контекста DBContext.
        /// </summary>
        public static void Initialize()
        {
            using (var db = new DBContext())
            {
                db.Database.Initialize(false);
            }
        }
    }
}