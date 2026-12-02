using SubjectQuiz.Questions;

namespace SubjectQuiz.Storage;

/// <summary>Звідки беруться запитання: файл чи пам’ять — ядро не знає.</summary>
public interface IQuestionStorage
{
    Task<List<Question>> LoadAsync();
    Task SaveAsync(List<Question> questions);
}