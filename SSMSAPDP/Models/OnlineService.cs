using SSMSAPDP.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSMSAPDP.Models
{
    public class OnlineService
    {
        [Key]
        public int ServiceId { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public string Type { get; set; } 
        public string Reason { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime DateRequested { get; set; } = DateTime.Now;
    }
}
