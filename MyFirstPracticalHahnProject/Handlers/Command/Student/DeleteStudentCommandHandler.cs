using MediatR;
using MyFirstPracticalHahnProject.Data;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;

public class DeleteStudentCommandHandler : IRequestHandler<DeleteStudentCommand, StudentVM>
{
    private readonly AppDbContext _context;

    public DeleteStudentCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<StudentVM> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        // Find the student
        var student = await _context.Students.FindAsync(new object[] { request.Id }, cancellationToken);

        if (student == null)
            throw new KeyNotFoundException("Student not found");

        // Remove from DB
        _context.Students.Remove(student);
        await _context.SaveChangesAsync(cancellationToken);

        // Return deleted StudentVM
        return new StudentVM
        {
            Id = student.Id,
            Name = student.Name,
            GradeId = student.GradeId
        };
    }
}
