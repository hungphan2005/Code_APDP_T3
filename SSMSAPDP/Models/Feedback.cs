// Trong Models/Feedback.cs (Code hoàn chỉnh)

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSMSAPDP.Models
{
    public class Feedback
    {
        [Key]
        public int FeedbackId { get; set; }


        [ForeignKey("User")]
        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [ForeignKey("Target")]
        public int TargetId { get; set; }
        public User? Target { get; set; }

        [Required(ErrorMessage = "The response content cannot be blank.")]
        public string Content { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;
    }
}