using System.ComponentModel.DataAnnotations;

namespace OnlineQuizSystem.Models
{
    public class Quiz
    {
        [Key]
        public int QuizId { get; set; }

        [Required]
        public string QuizTitle { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public int TimeLimitMinutes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}