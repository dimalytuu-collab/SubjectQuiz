namespace SubjectQuiz.Storage;

/// <summary>
/// Те, що справді лежить у файлі: спільні поля плюс словник
/// із даними, які потрібні конкретному різновиду.
/// </summary>
internal class QuestionRecord
{
    public int Id { get; set; }
    public string Kind { get; set; } = "";
    public string Text { get; set; } = "";
    public string Topic { get; set; } = "Загальна";
    public int MaxPoints { get; set; } = 1;
    public Dictionary<string, string> Data { get; set; } = new();
}