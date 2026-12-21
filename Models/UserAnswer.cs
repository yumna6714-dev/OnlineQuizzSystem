using System.ComponentModel.DataAnnotations;

namespace OnlineQuizSystem.Models
{
    public class UserAnswer
    {
        [Key]
        public int AnswerId { get; set; }

        public int UserId { get; set; }

        public int QuizId { get; set; }

        public int QuestionId { get; set; }

        public string SelectedAnswer { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }
}