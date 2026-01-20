using Microsoft.EntityFrameworkCore;
using SchoolMgmt.Dal.Data;
using SchoolMgmt.Dal.Entities;

namespace SchoolMgmt.Dal.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly SchoolContext _context;

    public StudentRepository(SchoolContext context)
    {
        _context = context;
    }

    public Task<List<Student>> GetAllAsync()
    {
        return _context.Students
            .Include(s => s.StudentSubjects)
            .ThenInclude(ss => ss.Subject)
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Student?> GetByIdAsync(int id)
    {
        return _context.Students
            .Include(s => s.StudentSubjects)
            .ThenInclude(ss => ss.Subject)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task AddAsync(Student student)
    {
        _context.Students.Add(student);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Student student)
    {
        _context.Students.Update(student);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Student student)
    {
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
    }
}
