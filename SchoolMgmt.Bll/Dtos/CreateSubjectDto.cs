namespace SchoolMgmt.Bll.Dtos;

public class CreateSubjectDto
{
    public string Name { get; set; } = string.Empty;
    public double MaxScore { get; set; } = 100;
}
