namespace OnlineQuizSystem.ViewModels
{
    public class QuizViewModel
    {
        public int QuizId { get; set; }

        public string QuizTitle { get; set; } = string.Empty;

        public int TimeLimitMinutes { get; set; }

        public List<QuizQuestionViewModel> Questions { get; set; } = new List<QuizQuestionViewModel>();
    }

    public class QuizQuestionViewModel
    {
        public int QuestionId { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public string OptionA { get; set; } = string.Empty;

        public string OptionB { get; set; } = string.Empty;

        public string OptionC { get; set; } = string.Empty;

        public string OptionD { get; set; } = string.Empty;

        public string SelectedAnswer { get; set; } = string.Empty;
    }
}