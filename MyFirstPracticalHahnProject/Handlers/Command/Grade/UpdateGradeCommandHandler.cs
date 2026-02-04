using MediatR;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;


public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, GradeVM>
{
    private readonly AppDbContext _context;

    public UpdateGradeCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GradeVM> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _context.Grades.FindAsync(new object[] { request.Id }, cancellationToken);

        if (grade == null)
            throw new KeyNotFoundException("Grade not found");

        grade.GradeName = request.GradeName;
        await _context.SaveChangesAsync(cancellationToken);

        return new GradeVM
        {
            GradeId = grade.GradeId,
            GradeName = grade.GradeName
        };
    }
}
