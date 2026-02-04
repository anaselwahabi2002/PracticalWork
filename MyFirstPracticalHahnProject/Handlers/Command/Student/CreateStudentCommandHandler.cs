using MediatR;
using Microsoft.EntityFrameworkCore;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.Models;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, StudentVM>
{
    private readonly AppDbContext _context;

    public CreateStudentCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StudentVM> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = new Student
        {
            Name = request.Name,
            GradeId = request.GradeId
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);

        var gradeName = await _context.Grades
            .Where(g => g.GradeId == student.GradeId)
            .Select(g => g.GradeName)
            .FirstAsync(cancellationToken); 

        return new StudentVM
        {
            Id = student.Id,
            Name = student.Name,
            GradeId = student.GradeId,
            GradeName = gradeName
        };
    }
}
