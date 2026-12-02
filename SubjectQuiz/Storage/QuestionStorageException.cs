namespace SubjectQuiz.Storage;

/// <summary>Помилка читання чи запису тесту, зрозуміла людині.</summary>
public class QuestionStorageException : Exception
{
    public QuestionStorageException(string message, Exception inner)
        : base(message, inner) { }
}