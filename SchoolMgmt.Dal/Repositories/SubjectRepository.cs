using Microsoft.EntityFrameworkCore;
using SchoolMgmt.Dal.Data;
using SchoolMgmt.Dal.Entities;

namespace SchoolMgmt.Dal.Repositories;

public class SubjectRepository : ISubjectRepository
{
    private readonly SchoolContext _context;

    public SubjectRepository(SchoolContext context)
    {
        _context = context;
    }

    public Task<List<Subject>> GetAllAsync()
    {
        return _context.Subjects.AsNoTracking().ToListAsync();
    }

    public Task<Subject?> GetByIdAsync(int id)
    {
        return _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
    }

    public Task<List<Subject>> SearchByNameAsync(string query)
    {
        return _context.Subjects
            .Include(s => s.StudentSubjects)
            .ThenInclude(ss => ss.Student)
            .Where(s => s.Name.Contains(query))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Subject subject)
    {
        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Subject subject)
    {
        _context.Subjects.Update(subject);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Subject subject)
    {
        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();
    }
}
