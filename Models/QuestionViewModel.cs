
namespace Web.Models
{
    public class QuestionViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public string CorrectAnswer { get; set; } = "";
        public string IncorrectAnswers { get; set; } = ""; // Newline separated
        public int Order { get; set; }
        
        // UI Helper
        public string? ValidationErrorMessage { get; set; }

        public Web.Data.Question ToEntity(int quizId)
        {
            var question = new Web.Data.Question
            {
                Id = Id,
                Text = Text,
                QuizId = quizId,
                Order = Order,
                Answers = new List<Web.Data.Answer>()
            };

            // Add correct answer
            if (!string.IsNullOrWhiteSpace(CorrectAnswer))
            {
                question.Answers.Add(new Web.Data.Answer
                {
                    Text = CorrectAnswer.Trim(),
                    IsCorrect = true,
                    Order = 1
                });
            }

            // Add incorrect answers
            if (!string.IsNullOrWhiteSpace(IncorrectAnswers))
            {
                var incorrectLines = IncorrectAnswers.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < incorrectLines.Length; i++)
                {
                    question.Answers.Add(new Web.Data.Answer
                    {
                        Text = incorrectLines[i].Trim(),
                        IsCorrect = false,
                        Order = i + 2
                    });
                }
            }

            return question;
        }

        public static QuestionViewModel FromEntity(Web.Data.Question question)
        {
            var vm = new QuestionViewModel
            {
                Id = question.Id,
                Text = question.Text,
                Order = question.Order
            };

            var correct = question.Answers.FirstOrDefault(a => a.IsCorrect);
            if (correct != null)
            {
                vm.CorrectAnswer = correct.Text;
            }

            var incorrect = question.Answers.Where(a => !a.IsCorrect).OrderBy(a => a.Order).Select(a => a.Text);
            vm.IncorrectAnswers = string.Join("\n", incorrect);

            return vm;
        }
    }
}
