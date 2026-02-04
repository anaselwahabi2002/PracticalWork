using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyFirstPracticalHahnProject.ViewModels.Grade.Create;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;
using MyFirstPracticalHahnProject.ViewModels.Grade.Update;

[ApiController]
[Route("api/grades")]
public class GradesController : ControllerBase
{
    private readonly IMediator _mediator;

    public GradesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IEnumerable<GradeVM>> GetGrades()
    {
        return await _mediator.Send(new GetGradesQuery());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GradeVM>> GetGrade(int id)
    {
        var grade = await _mediator.Send(new GetGradeByIdQuery { Id = id });
        return Ok(grade);
    }

    [HttpPost]
    public async Task<ActionResult<GradeVM>> CreateGrade(CreateGradeVM vm)
    {
        var grade = await _mediator.Send(new CreateGradeCommand { GradeName = vm.GradeName });
        return Ok(grade);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<GradeVM>> UpdateGrade(int id, EditGradeVM vm)
    {
        var grade = await _mediator.Send(new UpdateGradeCommand { Id = id, GradeName = vm.GradeName });
        return Ok(grade);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<GradeVM>> DeleteGrade(int id)
    {
        var grade = await _mediator.Send(new DeleteGradeCommand { Id = id });
        return Ok(grade);
    }
}
