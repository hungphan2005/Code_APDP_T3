using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSMSAPDP.Models
{
    public class Schedule
    {
        [Key]
        public int ScheduleId { get; set; }

        [Required(ErrorMessage = "Please select a study date")]
        public string DayOfWeek { get; set; } 

        [Required(ErrorMessage = "Enter start time")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "Enter end time")]
        public TimeSpan EndTime { get; set; }

        [Required(ErrorMessage = "Enter the classroom")]
        public string Room { get; set; }
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public virtual Course? Course { get; set; }
    }
}