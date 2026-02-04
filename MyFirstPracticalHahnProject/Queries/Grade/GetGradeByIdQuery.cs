using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class GetGradeByIdQuery : IRequest<GradeVM>
{
    public int Id { get; set; }
}
