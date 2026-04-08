using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Web.Data
{
    public class Quiz
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [InverseProperty("Quiz")]
        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    }

    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    }

    public class Question
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuizId { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        public int Order { get; set; }

        [ForeignKey("QuizId")]
        [InverseProperty("Questions")]
        public virtual Quiz Quiz { get; set; } = null!;

        [InverseProperty("Question")]
        public virtual List<Answer> Answers { get; set; } = new List<Answer>();
    }

    public class Answer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuestionId { get; set; }

        [Required]
        [StringLength(500)]
        public string Text { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public int Order { get; set; }

        [ForeignKey("QuestionId")]
        [InverseProperty("Answers")]
        public virtual Question Question { get; set; } = null!;
    }

    public class UserQuizResult
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuizId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // В реальном приложении это будет ID пользователя из Identity

        public int Score { get; set; }

        public int TotalQuestions { get; set; }

        public TimeSpan TimeTaken { get; set; }

        public DateTime CompletedDate { get; set; } = DateTime.Now;

        [ForeignKey("QuizId")]
        public virtual Quiz Quiz { get; set; } = null!;
    }
}