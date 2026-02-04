using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class UpdateGradeCommand : IRequest<GradeVM>
{
    public int Id { get; set; }
    public string GradeName { get; set; }
}
