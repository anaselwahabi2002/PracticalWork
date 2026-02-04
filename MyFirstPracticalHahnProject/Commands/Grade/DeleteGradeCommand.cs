using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class DeleteGradeCommand : IRequest<GradeVM>
{
    public int Id { get; set; }
}
