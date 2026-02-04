using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class CreateGradeCommand : IRequest<GradeVM>
{
    public string GradeName { get; set; }
}
