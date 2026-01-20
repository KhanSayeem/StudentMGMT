namespace SchoolMgmt.Bll.Dtos;

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public bool IsFeesPaid { get; set; }
}
