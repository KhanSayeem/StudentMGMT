using Microsoft.EntityFrameworkCore;
using SchoolMgmt.Dal.Data;
using SchoolMgmt.Dal.Entities;

namespace SchoolMgmt.Dal.Repositories;

public class StudentSubjectRepository : IStudentSubjectRepository
{
    private readonly SchoolContext _context;

    public StudentSubjectRepository(SchoolContext context)
    {
        _context = context;
    }

    public Task<StudentSubject?> GetAsync(int studentId, int subjectId)
    {
        return _context.StudentSubjects
            .Include(ss => ss.Subject)
            .Include(ss => ss.Student)
            .FirstOrDefaultAsync(ss => ss.StudentId == studentId && ss.SubjectId == subjectId);
    }

    public async Task AddAsync(StudentSubject studentSubject)
    {
        _context.StudentSubjects.Add(studentSubject);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(StudentSubject studentSubject)
    {
        _context.StudentSubjects.Update(studentSubject);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBySubjectIdAsync(int subjectId)
    {
        var records = await _context.StudentSubjects
            .Where(ss => ss.SubjectId == subjectId)
            .ToListAsync();
        
        if (records.Any())
        {
            _context.StudentSubjects.RemoveRange(records);
            await _context.SaveChangesAsync();
        }
    }
}
