using System.Text;

namespace SubjectQuiz.Questions;

public class MultipleChoiceQuestion : Question
{
    public List<string> Options { get; set; } = new();
    public List<int> CorrectNumbers { get; set; } = new();

    public MultipleChoiceQuestion() { }

    public MultipleChoiceQuestion(int id, string text, int[] correctNumbers,
        params string[] options)
        : base(id, text)
    {
        CorrectNumbers.AddRange(correctNumbers);
        Options.AddRange(options);
    }

    public MultipleChoiceQuestion(int id, string text, int maxPoints,
        int[] correctNumbers, params string[] options)
        : this(id, text, correctNumbers, options)
    {
        MaxPoints = maxPoints;
    }
public override string Kind => "multiple";

public override void WriteData(IDictionary<string, string> data)
{
    data["options"] = JoinValues(Options);
    data["correct"] = JoinNumbers(CorrectNumbers);
}

public override void ReadData(IReadOnlyDictionary<string, string> data)
{
    Options = ReadValues(data, "options");
    CorrectNumbers = ReadNumbers(data, "correct");
}
    /// <summary>Будь-який зайвий варіант — 0 балів; інакше пропорційно знайденому.</summary>
    public override int Score(string attempt)
    {
        if (CorrectNumbers.Count == 0 || !TryParseNumbers(attempt, out var chosen))
            return 0;

        var hits = 0;
        foreach (var number in chosen.Distinct())
        {
            if (!CorrectNumbers.Contains(number))
                return 0;
            hits++;
        }
        return MaxPoints * hits / CorrectNumbers.Count;
    }

    public override string CorrectAnswer =>
        string.Join(", ", CorrectNumbers.Select(n =>
            n >= 1 && n <= Options.Count ? $"{n}. {Options[n - 1]}" : n.ToString()));

    public override string Prompt => "Номери правильних варіантів через кому";

    public override string Details
    {
        get
        {
            var lines = new StringBuilder();
            for (var n = 1; n <= Options.Count; n++)
                lines.AppendLine($"  {n}. {Options[n - 1]}");
            return lines.ToString().TrimEnd();
        }
    }
}