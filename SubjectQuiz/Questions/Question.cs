namespace SubjectQuiz.Questions;

/// <summary>Одне запитання тесту: текст, правильна відповідь і бали.</summary>
public class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public string CorrectAnswer { get; set; } = "";
    public string Topic { get; set; } = "Загальна";
    public int MaxPoints { get; set; } = 1;

    public Question() { }

    public Question(int id, string text, string correctAnswer, int maxPoints = 1)
    {
        Id = id;
        Text = text;
        CorrectAnswer = correctAnswer;
        MaxPoints = maxPoints;
    }

    public int Score(string attempt) =>
        string.Equals(attempt.Trim(), CorrectAnswer.Trim(),
            StringComparison.CurrentCultureIgnoreCase)
            ? MaxPoints
            : 0;

    public override string ToString() => $"#{Id} [{Topic}] {Text}";
}
