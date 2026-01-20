using SchoolMgmt.Dal.Entities;

namespace SchoolMgmt.Dal.Data;

public static class DbInitializer
{
    public static void Seed(SchoolContext context)
    {
        // Recreate database to apply schema changes (FOR DEV ONLY)
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        if (context.Students.Any())
        {
            return;
        }

        var students = new List<Student>
        {
            new() { Name = "Amina Yusuf", Grade = "Grade 10", IsFeesPaid = false },
            new() { Name = "Brian Cole", Grade = "Grade 11", IsFeesPaid = true },
            new() { Name = "Chen Li", Grade = "Grade 12", IsFeesPaid = false }
        };

        var subjects = new List<Subject>
        {
            new() { Name = "Mathematics", MaxScore = 100 },
            new() { Name = "English", MaxScore = 100 },
            new() { Name = "Biology", MaxScore = 100 },
            new() { Name = "Computer Science", MaxScore = 100 }
        };

        context.Students.AddRange(students);
        context.Subjects.AddRange(subjects);
        context.SaveChanges();

        var enrollments = new List<StudentSubject>
        {
            new() { StudentId = students[0].Id, SubjectId = subjects[0].Id, Grade = 88 },
            new() { StudentId = students[0].Id, SubjectId = subjects[1].Id, Grade = 91 },
            new() { StudentId = students[1].Id, SubjectId = subjects[0].Id, Grade = 74 },
            new() { StudentId = students[1].Id, SubjectId = subjects[3].Id, Grade = 95 },
            new() { StudentId = students[2].Id, SubjectId = subjects[2].Id, Grade = 82 },
            new() { StudentId = students[2].Id, SubjectId = subjects[3].Id, Grade = 89 }
        };

        context.StudentSubjects.AddRange(enrollments);
        context.SaveChanges();
    }
}
