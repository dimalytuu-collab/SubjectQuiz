using System.Text;

namespace SubjectQuiz.Questions;

public class SingleChoiceQuestion : Question
{
    public List<string> Options { get; set; } = new();

    /// <summary>Номер правильного варіанта, починаючи з одиниці.</summary>
    public int CorrectNumber { get; set; }

    /// <summary>Варіант за номером, починаючи з одиниці.</summary>
    public string this[int number] => Options[number - 1];

    public SingleChoiceQuestion() { }
public override string Kind => "single";

public override void WriteData(IDictionary<string, string> data)
{
    data["options"] = JoinValues(Options);
    data["correct"] = JoinNumbers(new[] { CorrectNumber });
}

public override void ReadData(IReadOnlyDictionary<string, string> data)
{
    Options = ReadValues(data, "options");
    CorrectNumber = ReadNumbers(data, "correct").FirstOrDefault();
}
    // Короткий конструктор.
    public SingleChoiceQuestion(int id, string text, int correctNumber,
        params string[] options)
        : base(id, text)
    {
        CorrectNumber = correctNumber;
        Options.AddRange(options);
    }

    // Повний: додатково задає максимум балів.
    public SingleChoiceQuestion(int id, string text, int maxPoints,
        int correctNumber, params string[] options)
        : this(id, text, correctNumber, options)
    {
        MaxPoints = maxPoints;
    }

    public override int Score(string attempt) =>
        int.TryParse(attempt.Trim(), out var number) && number == CorrectNumber
            ? MaxPoints
            : 0;

    public override string CorrectAnswer =>
        CorrectNumber >= 1 && CorrectNumber <= Options.Count
            ? $"{CorrectNumber}. {this[CorrectNumber]}"
            : CorrectNumber.ToString();

    public override string Prompt => "Номер варіанта";

    public override string Details
    {
        get
        {
            var lines = new StringBuilder();
            for (var n = 1; n <= Options.Count; n++)
                lines.AppendLine($"  {n}. {this[n]}");
            return lines.ToString().TrimEnd();
        }
    }
}