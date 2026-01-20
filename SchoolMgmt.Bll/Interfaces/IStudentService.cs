using SchoolMgmt.Bll.Dtos;

namespace SchoolMgmt.Bll.Interfaces;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync();
    Task<StudentDetailDto?> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(CreateStudentDto dto);
    Task<bool> UpdateAsync(int id, UpdateStudentDto dto);
    Task<bool> DeleteAsync(int id);
    Task<bool> PayFeesAsync(int id);
    Task<bool> AssignGradeAsync(int id, AssignGradeDto dto);
}
