using SubjectQuiz.Questions;
using SubjectQuiz.Session;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Тест із предмета");

var questions = new List<Question>
{
    new SingleChoiceQuestion(1, "Яка команда створює репозиторій Git?", 2,
        "git start", "git init", "git new", "git create")
        { Topic = "Git" },
    new MultipleChoiceQuestion(2, "Які з цих типів C# цілочисельні?", 2,
        new[] { 1, 3 }, "int", "string", "long", "bool")
        { Topic = "C#" },
    new MatchingQuestion(3, "Зіставте тип і його призначення", 3,
        new[] { "int", "string", "bool" },
        new[] { "Текст", "Логічне значення", "Ціле число" },
        new[] { 3, 1, 2 })
        { Topic = "C#" },
    new SingleChoiceQuestion(4, "Як називається набір для розробки на .NET?", 2,
        "Runtime", "SDK", "IDE")
        { Topic = ".NET" }
};

Console.WriteLine($"Запитань у тесті: {questions.Count}.");

var summary = new QuizSummary(0, 0, 0);

foreach (var question in questions)
{
    Console.WriteLine();
    Console.WriteLine($"{question.Text} (балів: {question.MaxPoints})");
    if (question.Details != "")
        Console.WriteLine(question.Details);
    Console.Write($"{question.Prompt}: ");
    var attempt = Console.ReadLine() ?? "";

    var points = question.Score(attempt);
    summary += (points, question.MaxPoints);

    Console.WriteLine(points == question.MaxPoints
        ? $"Правильно. Бали: {points}."
        : $"Бали: {points} з {question.MaxPoints}. Правильна відповідь: {question.CorrectAnswer}");
}

Console.WriteLine();
Console.WriteLine(
    $"Підсумок: {summary.Points} з {summary.MaxPoints} балів " +
    $"({summary.Percent:F0}%), запитань: {summary.Asked}.");