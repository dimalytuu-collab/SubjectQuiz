using System.Text;

namespace SubjectQuiz.Questions;

public class MatchingQuestion : Question
{
    public List<string> Left { get; set; } = new();
    public List<string> Right { get; set; } = new();

    /// <summary>Для кожного пункту ліворуч — номер пари праворуч (з одиниці).</summary>
    public List<int> CorrectMatches { get; set; } = new();

    public MatchingQuestion() { }

    public MatchingQuestion(int id, string text, string[] left, string[] right,
        int[] correctMatches)
        : base(id, text)
    {
        Left.AddRange(left);
        Right.AddRange(right);
        CorrectMatches.AddRange(correctMatches);
    }

    public MatchingQuestion(int id, string text, int maxPoints, string[] left,
        string[] right, int[] correctMatches)
        : this(id, text, left, right, correctMatches)
    {
        MaxPoints = maxPoints;
    }

    /// <summary>Бали пропорційні кількості правильно зіставлених пар.</summary>
    public override int Score(string attempt)
    {
        if (Left.Count == 0 || CorrectMatches.Count != Left.Count
            || !TryParseNumbers(attempt, out var given)
            || given.Count != Left.Count)
            return 0;

        var matched = 0;
        for (var i = 0; i < Left.Count; i++)
            if (given[i] == CorrectMatches[i])
                matched++;
        return MaxPoints * matched / Left.Count;
    }
public override string Kind => "matching";

public override void WriteData(IDictionary<string, string> data)
{
    data["left"] = JoinValues(Left);
    data["right"] = JoinValues(Right);
    data["matches"] = JoinNumbers(CorrectMatches);
}

public override void ReadData(IReadOnlyDictionary<string, string> data)
{
    Left = ReadValues(data, "left");
    Right = ReadValues(data, "right");
    CorrectMatches = ReadNumbers(data, "matches");
}
    public override string CorrectAnswer =>
        string.Join(", ", CorrectMatches.Select((m, i) => $"{i + 1}-{m}"));

    public override string Prompt =>
        "Для кожного пункту номер пари через кому";

    public override string Details
    {
        get
        {
            var lines = new StringBuilder();
            lines.AppendLine("  Пункти:");
            for (var i = 0; i < Left.Count; i++)
                lines.AppendLine($"    {i + 1}. {Left[i]}");
            lines.AppendLine("  Пари:");
            for (var i = 0; i < Right.Count; i++)
                lines.AppendLine($"    {i + 1}. {Right[i]}");
            return lines.ToString().TrimEnd();
        }
    }
}