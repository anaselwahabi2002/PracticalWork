using MediatR;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;


public class DeleteGradeCommandHandler : IRequestHandler<DeleteGradeCommand, GradeVM>
{
    private readonly AppDbContext _context;

    public DeleteGradeCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GradeVM> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
    {
        var grade = await _context.Grades.FindAsync(new object[] { request.Id }, cancellationToken);

        if (grade == null)
            throw new KeyNotFoundException("Grade not found");

        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync(cancellationToken);

        return new GradeVM
        {
            GradeId = grade.GradeId,
            GradeName = grade.GradeName
        };
    }
}
