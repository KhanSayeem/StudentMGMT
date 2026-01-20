namespace SchoolMgmt.Bll.Dtos;

public class CreateStudentDto
{
    public string Name { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public bool IsFeesPaid { get; set; }
}
