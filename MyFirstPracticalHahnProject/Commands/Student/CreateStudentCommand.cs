using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class CreateStudentCommand : IRequest<StudentVM>
{
    public string Name { get; set; }
    public int GradeId { get; set; }
}
