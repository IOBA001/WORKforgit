using OnlainApiLernTeamwork.Entity;

namespace OnlainApiLernTeamwork.IRepository
{
    public interface IStudents
    {
        Task<bool> CreateStudents(Students students);
        
    }
}
