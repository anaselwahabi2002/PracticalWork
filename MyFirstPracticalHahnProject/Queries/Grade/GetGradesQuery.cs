using MediatR;
using MyFirstPracticalHahnProject.ViewModels.Grade.Read;

public class GetGradesQuery : IRequest<List<GradeVM>> { }
