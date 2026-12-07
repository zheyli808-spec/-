using Dapper;
using Mouse.Interfaces;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using MouseModel = Mouse.Core.Models.Mouse;

namespace Mouse.DataAccessLayer
{
    public class MouseDapperRepository : IRepository<MouseModel>
    {
        private readonly string _connectionString;

        public MouseDapperRepository()
        {
            _connectionString = ConfigurationManager
                .ConnectionStrings["MouseDatabase"].ConnectionString;
        }

        /// <summary>
        /// Добавляет новую мышку в базу данных.
        /// </summary>
        /// <param name="entity">Объект мышки, который необходимо добавить.</param>
        public void Add(MouseModel entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"
                    INSERT INTO Mice
                    (Name, Color, Age, Weight, IsVaccinated)
                    OUTPUT INSERTED.Id
                    VALUES
                    (@Name, @Color, @Age, @Weight, @IsVaccinated)";

                entity.ID = connection.ExecuteScalar<int>(sql, entity);
            }
        }

        /// <summary>
        /// Удаляет мышку из базы данных по её идентификатору.
        /// </summary>
        /// <param name="entity">Объект мышки, содержащий идентификатор для удаления.</param>
        public void Delete(MouseModel entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Mice WHERE Id = @Id";

                connection.Execute(sql, new { Id = entity.ID });
            }
        }

        /// <summary>
        /// Получает список всех мышек из базы данных.
        /// </summary>
        /// <returns>Список всех мышек.</returns>
        public List<MouseModel> GetAll()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Mice";

                return connection.Query<MouseModel>(sql).AsList();
            }
        }

        /// <summary>
        /// Находит мышку по её идентификатору.
        /// Если мышка не найдена, возвращает null.
        /// </summary>
        /// <param name="id">Идентификатор мышки для поиска.</param>
        /// <returns>Найденная мышка или null, если мышка отсутствует.</returns>
        public MouseModel GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Mice WHERE Id = @Id";

                return connection.QueryFirstOrDefault<MouseModel>(
                    sql, new { Id = id });
            }
        }

        /// <summary>
        /// Обновляет информацию о существующей мышке.
        /// </summary>
        /// <param name="entity">Объект мышки с обновлёнными данными.</param>
        public void Update(MouseModel entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"
                    UPDATE Mice
                    SET Name = @Name,
                        Color = @Color,
                        Age = @Age,
                        Weight = @Weight,
                        IsVaccinated = @IsVaccinated
                    WHERE Id = @Id";

                connection.Execute(sql, new
                {
                    Id = entity.ID,
                    entity.Name,
                    entity.Color,
                    entity.Age,
                    entity.Weight,
                    entity.IsVaccinated
                });
            }
        }
    }
}

