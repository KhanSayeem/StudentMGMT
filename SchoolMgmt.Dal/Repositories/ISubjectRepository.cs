using SchoolMgmt.Dal.Entities;

namespace SchoolMgmt.Dal.Repositories;

public interface ISubjectRepository
{
    Task<List<Subject>> GetAllAsync();
    Task<Subject?> GetByIdAsync(int id);
    Task<List<Subject>> SearchByNameAsync(string query);
    Task AddAsync(Subject subject);
    Task UpdateAsync(Subject subject);
    Task DeleteAsync(Subject subject);
}
