using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyFirstPracticalHahnProject.ViewModels.Student.Create;
using MyFirstPracticalHahnProject.ViewModels.Student.Read;
using MyFirstPracticalHahnProject.ViewModels.Student.Update;


namespace MyFirstPracticalHahnProject.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public StudentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IEnumerable<StudentVM>> GetStudents()
        {
            return await _mediator.Send(new GetStudentsQuery());
        }

        [HttpPost]
        public async Task<ActionResult<StudentVM>> CreateStudent(CreateStudentVM vm)
        {
            var student = await _mediator.Send(new CreateStudentCommand
            {
                Name = vm.Name,
                GradeId = vm.GradeId
            });
            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<StudentVM>> UpdateStudent(int id, UpdateStudentVM vm)
        {
            var updatedStudent = await _mediator.Send(new UpdateStudentCommand
            {
                Id = id,
                Name = vm.Name,
                GradeId = vm.GradeId
            });

            return Ok(updatedStudent);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<StudentVM>> DeleteStudent(int id)
        {
            var deletedStudent = await _mediator.Send(new DeleteStudentCommand { Id = id });
            return Ok(deletedStudent);
        }

    }
}
