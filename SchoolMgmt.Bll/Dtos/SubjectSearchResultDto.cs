namespace SchoolMgmt.Bll.Dtos;

public class SubjectSearchResultDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<SubjectGradeDto> Grades { get; set; } = new();
}
