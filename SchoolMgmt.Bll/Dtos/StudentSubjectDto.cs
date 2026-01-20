namespace SchoolMgmt.Bll.Dtos;

public class StudentSubjectDto
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public decimal Grade { get; set; }
}
