namespace SubjectQuiz.Questions;

/// <summary>Спільна основа всіх запитань тесту.</summary>
public abstract class Question
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
    public string Topic { get; set; } = "Загальна";
    public int MaxPoints { get; set; } = 1;

    protected Question() { }

    protected Question(int id, string text, int maxPoints = 1)
    {
        Id = id;
        Text = text;
        MaxPoints = maxPoints;
    }

    /// <summary>Скільки балів дає ця спроба. Кожен різновид — по-своєму.</summary>
    public abstract int Score(string attempt);

    /// <summary>Правильна відповідь текстом — для показу.</summary>
    public abstract string CorrectAnswer { get; }

    /// <summary>Підказка, як відповідати. Різновид може змінити.</summary>
    public virtual string Prompt => "Ваша відповідь";

    /// <summary>Додатковий текст під запитанням (наприклад, варіанти).</summary>
    public virtual string Details => "";

    /// <summary>Розбирає рядок на цілі числа: "1, 3" або "1 3".</summary>
    protected static bool TryParseNumbers(string text, out List<int> numbers)
    {
        numbers = new List<int>();
        var parts = text.Split(new[] { ',', ';', ' ' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var part in parts)
        {
            if (!int.TryParse(part, out var number))
                return false;
            numbers.Add(number);
        }
        return numbers.Count > 0;
    }

    public override string ToString() => $"#{Id} [{Topic}] {Text}";
}