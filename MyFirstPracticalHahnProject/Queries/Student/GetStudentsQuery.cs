using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class GetStudentsQuery : IRequest<List<StudentVM>>
{
}
