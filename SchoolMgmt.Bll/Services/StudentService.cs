using SchoolMgmt.Bll.Dtos;
using SchoolMgmt.Bll.Interfaces;
using SchoolMgmt.Dal.Entities;
using SchoolMgmt.Dal.Repositories;

namespace SchoolMgmt.Bll.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IStudentSubjectRepository _studentSubjectRepository;

    public StudentService(
        IStudentRepository studentRepository,
        ISubjectRepository subjectRepository,
        IStudentSubjectRepository studentSubjectRepository)
    {
        _studentRepository = studentRepository;
        _subjectRepository = subjectRepository;
        _studentSubjectRepository = studentSubjectRepository;
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await _studentRepository.GetAllAsync();
        return students
            .Select(s => new StudentDto
            {
                Id = s.Id,
                Name = s.Name,
                Grade = s.Grade,
                IsFeesPaid = s.IsFeesPaid
            })
            .ToList();
    }

    public async Task<StudentDetailDto?> GetByIdAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return null;
        }

        return new StudentDetailDto
        {
            Id = student.Id,
            Name = student.Name,
            Grade = student.Grade,
            IsFeesPaid = student.IsFeesPaid,
            Subjects = student.StudentSubjects
                .Select(ss => new StudentSubjectDto
                {
                    SubjectId = ss.SubjectId,
                    SubjectName = ss.Subject.Name,
                    Grade = ss.Grade
                })
                .ToList()
        };
    }

    public async Task<StudentDto> CreateAsync(CreateStudentDto dto)
    {
        var student = new Student
        {
            Name = dto.Name,
            Grade = dto.Grade,
            IsFeesPaid = dto.IsFeesPaid
        };

        await _studentRepository.AddAsync(student);

        return new StudentDto
        {
            Id = student.Id,
            Name = student.Name,
            Grade = student.Grade,
            IsFeesPaid = student.IsFeesPaid
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return false;
        }

        student.Name = dto.Name;
        student.Grade = dto.Grade;
        student.IsFeesPaid = dto.IsFeesPaid;

        await _studentRepository.UpdateAsync(student);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return false;
        }

        await _studentRepository.DeleteAsync(student);
        return true;
    }

    public async Task<bool> PayFeesAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return false;
        }

        if (student.IsFeesPaid)
        {
            return true;
        }

        student.IsFeesPaid = true;
        await _studentRepository.UpdateAsync(student);
        return true;
    }

    public async Task<bool> AssignGradeAsync(int id, AssignGradeDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
        {
            return false;
        }

        var subject = await _subjectRepository.GetByIdAsync(dto.SubjectId);
        if (subject is null)
        {
            return false;
        }

        var existing = await _studentSubjectRepository.GetAsync(id, dto.SubjectId);
        if (existing is null)
        {
            var studentSubject = new StudentSubject
            {
                StudentId = id,
                SubjectId = dto.SubjectId,
                Grade = dto.Grade
            };

            await _studentSubjectRepository.AddAsync(studentSubject);
            return true;
        }

        existing.Grade = dto.Grade;
        await _studentSubjectRepository.UpdateAsync(existing);
        return true;
    }
}
