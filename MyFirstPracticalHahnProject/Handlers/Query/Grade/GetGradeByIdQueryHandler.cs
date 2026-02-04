using MediatR;
using Microsoft.EntityFrameworkCore;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class GetGradeByIdQueryHandler : IRequestHandler<GetGradeByIdQuery, GradeVM>
{
    private readonly AppDbContext _context;

    public GetGradeByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<GradeVM> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
    {
        var grade = await _context.Grades
            .Where(g => g.GradeId == request.Id)
            .Select(g => new GradeVM
            {
                GradeId = g.GradeId,
                GradeName = g.GradeName
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (grade == null)
            throw new KeyNotFoundException("Grade not found");

        return grade;
    }

}
