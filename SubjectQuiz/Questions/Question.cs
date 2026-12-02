using System.Globalization;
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
/// <summary>Позначка різновиду: під нею запитання пишуть у файл.</summary>
public abstract string Kind { get; }

/// <summary>Записує власні дані різновиду до словника.</summary>
public abstract void WriteData(IDictionary<string, string> data);

/// <summary>Читає власні дані різновиду зі словника.</summary>
public abstract void ReadData(IReadOnlyDictionary<string, string> data);

// Допоміжні методи для різновидів. Роздільник ";" не може трапитися
// всередині значення, інакше під час читання елементів стане більше.
protected static string JoinValues(IEnumerable<string> values)
{
    var list = values.ToList();
    foreach (var value in list)
        if (value.Contains(';'))
            throw new InvalidOperationException(
                $"Значення «{value}» містить ';'.");
    return string.Join(";", list);
}

protected static List<string> ReadValues(
    IReadOnlyDictionary<string, string> data, string key) =>
    data.TryGetValue(key, out var text)
        ? text.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList()
        : new List<string>();

// Числа в файл пишуть лише за незмінними правилами, з однаковим записом
// на будь-якій машині.
protected static string JoinNumbers(IEnumerable<int> numbers) =>
    string.Join(";", numbers.Select(n => n.ToString(CultureInfo.InvariantCulture)));

protected static List<int> ReadNumbers(
    IReadOnlyDictionary<string, string> data, string key) =>
    ReadValues(data, key)
        .Select(part => int.TryParse(part, NumberStyles.Integer,
            CultureInfo.InvariantCulture, out var n) ? n : 0)
        .ToList();
    public override string ToString() => $"#{Id} [{Topic}] {Text}";
}