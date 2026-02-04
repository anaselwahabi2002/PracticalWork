using System.ComponentModel.DataAnnotations;


namespace MyFirstPracticalHahnProject.ViewModels.Student.Create
{
    public class CreateStudentVM
    {
        [Required]
        [Length(5, 50)]
        public string Name { get; set; }

        [Required]
        public int GradeId { get; set; }
    }
}
