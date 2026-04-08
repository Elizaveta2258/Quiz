using Microsoft.EntityFrameworkCore;
using Web.Data;

namespace Web.Services
{
    public interface IQuizService
    {
        Task<List<Quiz>> GetAllQuizzesAsync(int? userId = null);
        Task<Quiz?> GetQuizByIdAsync(int id);
        Task<int> CreateQuizAsync(Quiz quiz);
        Task<bool> UpdateQuizAsync(Quiz quiz);
        Task<bool> DeleteQuizAsync(int id);
        Task<List<Question>> GetQuestionsByQuizIdAsync(int quizId);
        Task<int> CreateQuestionAsync(Question question);
        Task<bool> UpdateQuestionAsync(Question question);
        Task<bool> DeleteQuestionAsync(int id);
        Task<List<Answer>> GetAnswersByQuestionIdAsync(int questionId);
        Task<int> CreateAnswerAsync(Answer answer);
        Task<bool> UpdateAnswerAsync(Answer answer);
        Task<bool> DeleteAnswerAsync(int id);
        Task<int> SaveQuizResultAsync(UserQuizResult result);
        Task<List<Question>> GetAllQuestionsAsync(int? userId = null);
    }

    public class QuizService : IQuizService
    {
        private readonly QuizContext _context;

        public QuizService(QuizContext context)
        {
            _context = context;
        }

        public async Task<List<Quiz>> GetAllQuizzesAsync(int? userId = null)
        {
            var query = _context.Quizzes
                .AsNoTracking()
                .Include(q => q.User)
                .Where(q => q.IsActive);
            
            if (userId.HasValue)
            {
                query = query.Where(q => q.UserId == userId);
            }
            return await query.ToListAsync();
        }

        public async Task<Quiz?> GetQuizByIdAsync(int id)
        {
            return await _context.Quizzes
                .AsNoTracking()
                .Include(q => q.User)
                .Include(q => q.Questions)
                    .ThenInclude(qq => qq.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<int> CreateQuizAsync(Quiz quiz)
        {
            quiz.CreatedDate = DateTime.Now;
            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync();
            return quiz.Id;
        }

        public async Task<bool> UpdateQuizAsync(Quiz quiz)
        {
            var existing = _context.Quizzes.Local.FirstOrDefault(e => e.Id == quiz.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(quiz);
            }
            else
            {
                _context.Entry(quiz).State = EntityState.Modified;
            }
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteQuizAsync(int id)
        {
            var quiz = await _context.Quizzes.FindAsync(id);
            if (quiz != null)
            {
                quiz.IsActive = false; // Логическое удаление
                _context.Entry(quiz).State = EntityState.Modified;
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }

        public async Task<List<Question>> GetQuestionsByQuizIdAsync(int quizId)
        {
            return await _context.Questions
                .AsNoTracking()
                .Where(q => q.QuizId == quizId)
                .OrderBy(q => q.Order)
                .ToListAsync();
        }

        public async Task<int> CreateQuestionAsync(Question question)
        {
            // Ensure no ID conflict if manually set 0 or default
            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            return question.Id;
        }

        public async Task<bool> UpdateQuestionAsync(Question question)
        {
            var existing = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(e => e.Id == question.Id);

            if (existing != null)
            {
                // Update scalar properties
                _context.Entry(existing).CurrentValues.SetValues(question);

                // Replace answers logic:
                // 1. Remove existing answers
                _context.Answers.RemoveRange(existing.Answers);
                
                // 2. Add new answers
                foreach (var answer in question.Answers)
                {
                    // Ensure new answer is treated as new
                    answer.Id = 0;
                    answer.QuestionId = existing.Id;
                    _context.Answers.Add(answer);
                }
            }
            else
            {
                // Fallback for detached/new scenarios if necessary, though typical flow hits 'existing'
                _context.Entry(question).State = EntityState.Modified;
            }

            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteQuestionAsync(int id)
        {
            var question = await _context.Questions.FindAsync(id);
            if (question != null)
            {
                // Удаляем все ответы на этот вопрос
                // Answers might not be loaded if FindAsync just grabbed the entity
                var answers = await _context.Answers.Where(a => a.QuestionId == id).ToListAsync();
                _context.Answers.RemoveRange(answers);
                
                _context.Questions.Remove(question);
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }

        public async Task<List<Answer>> GetAnswersByQuestionIdAsync(int questionId)
        {
            return await _context.Answers
                .AsNoTracking()
                .Where(a => a.QuestionId == questionId)
                .OrderBy(a => a.Order)
                .ToListAsync();
        }

        public async Task<int> CreateAnswerAsync(Answer answer)
        {
            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();
            return answer.Id;
        }

        public async Task<bool> UpdateAnswerAsync(Answer answer)
        {
             var existing = _context.Answers.Local.FirstOrDefault(e => e.Id == answer.Id);
            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(answer);
            }
            else
            {
                _context.Entry(answer).State = EntityState.Modified;
            }
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteAnswerAsync(int id)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer != null)
            {
                _context.Answers.Remove(answer);
                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }

        public async Task<int> SaveQuizResultAsync(UserQuizResult result)
        {
            _context.UserQuizResults.Add(result);
            await _context.SaveChangesAsync();
            return result.Id;
        }

        public async Task<List<Question>> GetAllQuestionsAsync(int? userId = null)
        {
            var query = _context.Questions
                .AsNoTracking()
                .Include(q => q.Answers)
                .Include(q => q.Quiz)
                .Where(q => q.Quiz.IsActive);

            if (userId.HasValue)
            {
                query = query.Where(q => q.Quiz.UserId == userId.Value);
            }

            return await query.ToListAsync();
        }
    }
}