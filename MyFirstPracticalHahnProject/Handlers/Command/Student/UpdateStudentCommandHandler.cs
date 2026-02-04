using MediatR;
using Microsoft.EntityFrameworkCore;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;
using System.Threading;
using System.Threading.Tasks;

public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, StudentVM>
{
    private readonly AppDbContext _context;

    public UpdateStudentCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StudentVM> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        // Find the student
        var student = await _context.Students.FindAsync(new object[] { request.Id }, cancellationToken);

        if (student == null)
            throw new KeyNotFoundException("Student not found");

        // Update properties
        student.Name = request.Name;
        student.GradeId = request.GradeId;

        // Save changes
        await _context.SaveChangesAsync(cancellationToken);

        // Return updated StudentVM
        return new StudentVM
        {
            Id = student.Id,
            Name = student.Name,
            GradeId = student.GradeId
        };
    }
}
