using SubjectQuiz.Questions;
using SubjectQuiz.Review;
using SubjectQuiz.Session;
using SubjectQuiz.Storage;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Тест із предмета");

// Path.Combine складає шлях із правильним роздільником:
// \ у Windows, / у Linux і macOS.
var file = Path.Combine(AppContext.BaseDirectory, "data", "quiz.json");
var storage = new JsonQuestionStorage(file);

try
{
    // Ознака першого запуску — відсутній файл, а не порожній перелік:
    // порожнім він буває й тоді, коли у файлі лише невідомі різновиди.
    if (!File.Exists(storage.FilePath))
    {
        await storage.SaveAsync(SampleQuestionStorage.Questions());
        Console.WriteLine($"Створено зразковий тест: {storage.FilePath}");
    }

    IQuestionOrder order = new ShuffleOrder();
    var session = new QuizSession(storage, order);

    var questions = await session.QuestionsAsync();
    Console.WriteLine($"Запитань: {questions.Count}, порядок: {session.OrderName}.");

    foreach (var question in questions)
    {
        Console.WriteLine();
        Console.WriteLine($"{question.Text} (балів: {question.MaxPoints})");
        if (question.Details != "")
            Console.WriteLine(question.Details);
        Console.Write($"{question.Prompt}: ");
        var attempt = Console.ReadLine() ?? "";

        var points = session.Answer(question, attempt);
        Console.WriteLine(points == question.MaxPoints
            ? $"Правильно. Бали: {points}."
            : $"Бали: {points} з {question.MaxPoints}. Правильна відповідь: {question.CorrectAnswer}");
    }

    var summary = session.Summary;
    Console.WriteLine();
    Console.WriteLine(
        $"Підсумок: {summary.Points} з {summary.MaxPoints} балів " +
        $"({summary.Percent:F0}%), запитань: {summary.Asked}.");

    if (session.NeedAttention.Count > 0)
    {
        Console.WriteLine("Повторити варто:");
        foreach (var question in session.NeedAttention)
            Console.WriteLine($"  {question.Text}");
    }
}
catch (QuestionStorageException ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine("Виправте або видаліть файл тесту й запустіть ще раз.");
}
