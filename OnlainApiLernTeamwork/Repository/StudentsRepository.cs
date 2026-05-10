using Dapper;
using OnlainApiLernTeamwork.Entity;
using OnlainApiLernTeamwork.IRepository;
using System.Data;

namespace OnlainApiLernTeamwork.Repository
{
    public class StudentsRepository : IStudents
    {
        private readonly IDbConnection _connection;
        public StudentsRepository(IDbConnection connection)
        {
            _connection = connection;
        }
        public async Task<bool> CreateStudents(Students students)
        {
            var create = await _connection.ExecuteAsync("spRegistryStudents",
                new
                {
                    Name = students.Name,
                    LastName = students.LastName,
                    Gmail = students.Gmail,
                    password = students.password
                },
                  commandType: CommandType.StoredProcedure);
            return create > 0;
        }
    }
}
