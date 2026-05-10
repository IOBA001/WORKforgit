using OnlainApiLernTeamwork.Entity;

namespace OnlainApiLernTeamwork.IRepository
{
    public interface IInstructors
    {
        Task<bool> CreateInstructors(Instructor instructor);
    }
}
