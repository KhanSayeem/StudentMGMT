namespace SchoolMgmt.Bll.Dtos;

public class StudentDetailDto : StudentDto
{
    public List<StudentSubjectDto> Subjects { get; set; } = new();
}
