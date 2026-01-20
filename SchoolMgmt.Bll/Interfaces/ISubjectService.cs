using SchoolMgmt.Bll.Dtos;

namespace SchoolMgmt.Bll.Interfaces;

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync();
    Task<SubjectDto> CreateAsync(CreateSubjectDto dto);
    Task<bool> UpdateAsync(int id, UpdateSubjectDto dto);
    Task<bool> DeleteAsync(int id);
    Task<List<SubjectSearchResultDto>> SearchAsync(string query);
}
