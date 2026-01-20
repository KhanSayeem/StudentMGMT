namespace SchoolMgmt.Bll.Dtos;

public class SubjectGradeDto
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public decimal Grade { get; set; }
}
