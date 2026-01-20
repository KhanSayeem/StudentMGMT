using SchoolMgmt.Bll.Dtos;
using SchoolMgmt.Bll.Interfaces;
using SchoolMgmt.Dal.Entities;
using SchoolMgmt.Dal.Repositories;

namespace SchoolMgmt.Bll.Services;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly IStudentSubjectRepository _studentSubjectRepository;

    public SubjectService(ISubjectRepository subjectRepository, IStudentSubjectRepository studentSubjectRepository)
    {
        _subjectRepository = subjectRepository;
        _studentSubjectRepository = studentSubjectRepository;
    }

    public async Task<List<SubjectDto>> GetAllAsync()
    {
        var subjects = await _subjectRepository.GetAllAsync();
        return subjects
            .Select(s => new SubjectDto
            {
                Id = s.Id,
                Name = s.Name,
                MaxScore = s.MaxScore
            })
            .ToList();
    }

    public async Task<SubjectDto> CreateAsync(CreateSubjectDto dto)
    {
        var subject = new Subject { Name = dto.Name, MaxScore = dto.MaxScore };
        await _subjectRepository.AddAsync(subject);

        return new SubjectDto
        {
            Id = subject.Id,
            Name = subject.Name,
            MaxScore = subject.MaxScore
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdateSubjectDto dto)
    {
        var subject = await _subjectRepository.GetByIdAsync(id);
        if (subject is null)
        {
            return false;
        }

        subject.Name = dto.Name;
        subject.MaxScore = dto.MaxScore;
        await _subjectRepository.UpdateAsync(subject);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var subject = await _subjectRepository.GetByIdAsync(id);
        if (subject is null)
        {
            return false;
        }

        // Cascade delete enrollments first
        await _studentSubjectRepository.DeleteBySubjectIdAsync(id);

        await _subjectRepository.DeleteAsync(subject);
        return true;
    }

    public async Task<List<SubjectSearchResultDto>> SearchAsync(string query)
    {
        var subjects = await _subjectRepository.SearchByNameAsync(query);

        return subjects.Select(subject => new SubjectSearchResultDto
        {
            Id = subject.Id,
            Name = subject.Name,
            Grades = subject.StudentSubjects
                .Select(ss => new SubjectGradeDto
                {
                    StudentId = ss.StudentId,
                    StudentName = ss.Student.Name,
                    Grade = ss.Grade
                })
                .ToList()
        }).ToList();
    }
}
