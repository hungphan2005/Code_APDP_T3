using SSMSAPDP.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSMSAPDP.Models
{
    public class Tuition
    {
        [Key]
        public int TuitionId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public decimal Amount { get; set; }
        public bool Paid { get; set; } = false;
        public DateTime? PaymentDate { get; set; }
    }
}
