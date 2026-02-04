using System.ComponentModel.DataAnnotations;

namespace MyFirstPracticalHahnProject.Models
{
    public class Grade
    {
        [Key]
        public int GradeId { get; set; }
        public string GradeName { get; set; }
        public IList<Student> Students { get; set; }
    }
}
