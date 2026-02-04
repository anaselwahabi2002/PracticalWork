using MediatR;
using Microsoft.EntityFrameworkCore;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class GetStudentsQueryHandler : IRequestHandler<GetStudentsQuery, List<StudentVM>>
{
    private readonly AppDbContext _context;

    public GetStudentsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StudentVM>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Students
            .Include(s => s.Grade)
            .Select(s => new StudentVM
            {
                Id = s.Id,
                Name = s.Name,
                GradeId = s.GradeId,
                GradeName = s.Grade.GradeName
            })
            .ToListAsync();
    }
}
