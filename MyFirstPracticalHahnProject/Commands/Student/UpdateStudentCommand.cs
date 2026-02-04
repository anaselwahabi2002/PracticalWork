using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class UpdateStudentCommand : IRequest<StudentVM>
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int GradeId { get; set; }
}
