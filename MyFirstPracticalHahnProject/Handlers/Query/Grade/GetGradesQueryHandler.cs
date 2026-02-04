using MediatR;
using Microsoft.EntityFrameworkCore;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class GetGradesQueryHandler : IRequestHandler<GetGradesQuery, List<GradeVM>>
{
    private readonly AppDbContext _context;

    public GetGradesQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<GradeVM>> Handle(GetGradesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Grades
            .Select(g => new GradeVM
            {
                GradeId = g.GradeId,
                GradeName = g.GradeName
            })
            .ToListAsync(cancellationToken);
    }
}
