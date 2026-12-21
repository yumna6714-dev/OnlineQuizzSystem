using System;
using System.ComponentModel.DataAnnotations;

namespace OnlineQuizSystem.Models
{
    public class QuizResult
    {
        [Key]
        public int ResultId { get; set; }

        public int UserId { get; set; }

        public int TotalQuestions { get; set; }

        public int CorrectAnswers { get; set; }

        public int Marks { get; set; }

        public DateTime QuizDate { get; set; } = DateTime.Now;
    }
}