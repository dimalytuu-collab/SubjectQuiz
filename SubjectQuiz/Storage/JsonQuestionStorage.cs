using System.Text.Encodings.Web;
using System.Text.Json;
using SubjectQuiz.Questions;

namespace SubjectQuiz.Storage;

public class JsonQuestionStorage : IQuestionStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Без цього кирилиця у файлі перетвориться на \u0410\u0411...
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string path;

    public JsonQuestionStorage(string path) => this.path = path;

    public string FilePath => path;

    public async Task<List<Question>> LoadAsync()
    {
        if (!File.Exists(path))
            return new List<Question>();

        string json;
        try
        {
            json = await File.ReadAllTextAsync(path);
        }
        catch (IOException ex)
        {
            throw new QuestionStorageException(
                $"Не вдалося прочитати файл {path}.", ex);
        }

        List<QuestionRecord>? records;
        try
        {
            records = JsonSerializer.Deserialize<List<QuestionRecord>>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new QuestionStorageException(
                $"Файл {path} пошкоджено: це не коректний JSON.", ex);
        }

        var questions = new List<Question>();
        foreach (var record in records ?? new List<QuestionRecord>())
        {
            var question = QuestionFactory.FromRecord(record);
            // Запис невідомого різновиду пропускають, решту читають.
            if (question is not null)
                questions.Add(question);
        }
        return questions;
    }

    public async Task SaveAsync(List<Question> questions)
    {
        var records = new List<QuestionRecord>();
        foreach (var question in questions)
            records.Add(QuestionFactory.ToRecord(question));

        var json = JsonSerializer.Serialize(records, JsonOptions);

        try
        {
            var folder = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(folder))
                Directory.CreateDirectory(folder);
            await File.WriteAllTextAsync(path, json);
        }
        catch (Exception ex)
            when (ex is IOException or UnauthorizedAccessException)
        {
            throw new QuestionStorageException(
                $"Не вдалося записати файл {path}.", ex);
        }
    }
}