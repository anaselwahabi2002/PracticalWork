using MediatR;

using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.Models;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;


public class CreateGradeCommandHandler : IRequestHandler<CreateGradeCommand, GradeVM>
{
    private readonly AppDbContext _context;

    public CreateGradeCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GradeVM> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = new Grade
        {
            GradeName = request.GradeName
        };

        _context.Grades.Add(grade);
        await _context.SaveChangesAsync(cancellationToken);

        return new GradeVM
        {
            GradeId = grade.GradeId,
            GradeName = grade.GradeName
        };
    }
}
