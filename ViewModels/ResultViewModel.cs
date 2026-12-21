using System;

namespace OnlineQuizSystem.ViewModels
{
    public class ResultViewModel
    {
        public int ResultId { get; set; }

        public string QuizTitle { get; set; } = string.Empty;

        public int TotalQuestions { get; set; }

        public int CorrectAnswers { get; set; }

        public int WrongAnswers { get; set; }

        public int Marks { get; set; }

        public decimal Percentage { get; set; }

        public DateTime QuizDate { get; set; }
    }
}