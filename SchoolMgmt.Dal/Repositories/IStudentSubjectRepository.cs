using SchoolMgmt.Dal.Entities;

namespace SchoolMgmt.Dal.Repositories;

public interface IStudentSubjectRepository
{
    Task<StudentSubject?> GetAsync(int studentId, int subjectId);
    Task AddAsync(StudentSubject studentSubject);
    Task UpdateAsync(StudentSubject studentSubject);
    Task DeleteBySubjectIdAsync(int subjectId);
}
