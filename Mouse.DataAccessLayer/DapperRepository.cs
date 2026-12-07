using Dapper;
using Microsoft.IdentityModel.Protocols;
using Mouse.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

namespace Mouse.DataAccessLayer
{
    public class DapperRepository<T> : IRepository<T>
        where T : class, IDomainObject
    {
        private readonly string _connectionString;
        private readonly string _tableName;

        public DapperRepository(string tableName = "Mice")
        {
            _connectionString = System.Configuration.ConfigurationManager
            .ConnectionStrings["MouseDatabase"].ConnectionString;

            _tableName = tableName;
        }


        /// <summary>
        /// Добавляет новую запись в таблицу базы данных.
        /// Автоматически формирует SQL-запрос на основе свойств объекта.
        /// </summary>
        /// <param name="entity">Объект, который необходимо добавить в базу данных.</param>
        public void Add(T entity)
        {
            using (var connection =
                new SqlConnection(_connectionString))
            {
                var properties = typeof(T).GetProperties()
                    .Where(p => p.Name != "Id"
                             && p.Name != "ID");

                var columns = string.Join(", ",
                    properties.Select(p => p.Name));

                var parameters = string.Join(", ",
                    properties.Select(p => "@" + p.Name));

                string sql = $"INSERT INTO {_tableName} " +
                    $"({columns}) VALUES ({parameters})";

                connection.Execute(sql, entity);
            }
        }


        /// <summary>
        /// Удаляет запись из таблицы базы данных по её идентификатору.
        /// </summary>
        /// <param name="entity">Объект, содержащий идентификатор удаляемой записи.</param>
        public void Delete(T entity)
        {
            using (var connection =
                new SqlConnection(_connectionString))
            {
                string sql =
                    $"DELETE FROM {_tableName} WHERE Id = @Id";

                connection.Execute(sql, new { Id = entity.ID });
            }
        }


        /// <summary>
        /// Получает все записи из таблицы базы данных.
        /// Дополнительно выводит количество записей в консоль.
        /// </summary>
        /// <returns>Список всех записей таблицы.</returns>
        public List<T> GetAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Mice";
                int count = connection.ExecuteScalar<int>(sql);

                Console.WriteLine("Записей в базе Dapper: " + count);

                sql = "SELECT * FROM Mice";
                return connection.Query<T>(sql).ToList();
            }
        }


        /// <summary>
        /// Находит запись в таблице по указанному идентификатору.
        /// Если запись не найдена, возвращает null.
        /// </summary>
        /// <param name="id">Идентификатор записи для поиска.</param>
        /// <returns>Найденная запись или null, если запись отсутствует.</returns>
        public T GetById(int id)
        {
            using (var connection =
                new SqlConnection(_connectionString))
            {
                string sql =
                    $"SELECT * FROM {_tableName} WHERE Id = @Id";

                return connection.QueryFirstOrDefault<T>(
                    sql, new { Id = id });
            }
        }


        /// <summary>
        /// Обновляет данные существующей записи в базе данных
        /// по её идентификатору.
        /// </summary>
        /// <param name="entity">Объект с обновлёнными данными записи.</param>
        public void Update(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var properties = typeof(T).GetProperties()
                    .Where(p => p.Name != "Id" && p.Name != "ID");

                var setValues = string.Join(", ",
                    properties.Select(p => p.Name + " = @" + p.Name));

                string sql = $"UPDATE {_tableName} SET {setValues} WHERE Id = @Id";

                var parameters = new DynamicParameters(entity);
                parameters.Add("Id", entity.ID);

                connection.Execute(sql, parameters);
            }
        }
                

    }
}
