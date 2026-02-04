using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class DeleteStudentCommand : IRequest<StudentVM>
{
    public int Id { get; set; }
}
