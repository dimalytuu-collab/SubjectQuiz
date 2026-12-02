using SubjectQuiz.Questions;
using SubjectQuiz.Review;
using SubjectQuiz.Session;
using SubjectQuiz.Storage;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Тест із предмета");

// Тут і тільки тут вирішують, з чого складається тест.
IQuestionStorage storage = new SampleQuestionStorage();
IQuestionOrder order = new SequentialOrder();
var session = new QuizSession(storage, order);

var questions = session.Questions();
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