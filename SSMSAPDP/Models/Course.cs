using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSMSAPDP.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Course name cannot be blank")]
        public string Name { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Tuition must be greater than 0")]
        public decimal Fee { get; set; }

        public string? Schedule { get; set; }

        [ForeignKey("Teacher")]
        public int? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public ICollection<Schedule>? Schedules { get; set; }

        public ICollection<Enrollment>? Enrollments { get; set; }

        public ICollection<Grade>? Grades { get; set; }
    }
}