using SubjectQuiz.Questions;

namespace SubjectQuiz.Storage;

/// <summary>Звідки беруться запитання: файл чи пам’ять — ядро не знає.</summary>
public interface IQuestionStorage
{
    List<Question> Load();
}