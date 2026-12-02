namespace SubjectQuiz.Session;

/// <summary>Підсумок тесту: скільки запитано й скільки балів набрано.</summary>
public record QuizSummary(int Asked, int Points, int MaxPoints)
{
    public double Percent => MaxPoints == 0 ? 0 : 100.0 * Points / MaxPoints;

    /// <summary>Додає до підсумку результат одного запитання.</summary>
    public static QuizSummary operator +(QuizSummary s, (int Points, int Max) result) =>
        new(s.Asked + 1, s.Points + result.Points, s.MaxPoints + result.Max);
}