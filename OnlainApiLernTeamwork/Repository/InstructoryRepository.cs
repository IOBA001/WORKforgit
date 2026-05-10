using Dapper;
using OnlainApiLernTeamwork.Entity;
using OnlainApiLernTeamwork.IRepository;
using System.Data;

namespace OnlainApiLernTeamwork.Repository
{
    public class InstructoryRepository : IInstructors
    {
        private readonly IDbConnection _instructors;
        public InstructoryRepository(IDbConnection instructors)
        {
            _instructors = instructors;
        }
        public async Task<bool> CreateInstructors(Instructor instructor)
        {
            var crate = await _instructors.ExecuteAsync("spRegistryInstructors",

                new
                {
                    Name = instructor.Name,
                    LastName = instructor.LastName,
                    Gmail = instructor.Gmail,
                    password = instructor.password,
                    MobailNumber = instructor.MobailNumber,
                },
                 commandType: CommandType.StoredProcedure);
                 return crate > 0;
        }
    }
}