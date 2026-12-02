using System.Text;
using SubjectQuiz.Questions;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine("Тест із предмета");

var questions = new List<Question>
{
    new Question(1, "Скільки бітів у байті?", "8") { Topic = "Інформатика" },
    new Question(2, "Яка команда створює репозиторій Git?", "git init", 2)
        { Topic = "Git" },
    new Question(3, "Як називається набір для розробки на .NET?", "SDK")
        { Topic = ".NET" },
    new Question(4, "Яка мова програмування є основною в цьому курсі?", "C#")
        { Topic = ".NET" }
};

Console.WriteLine($"Запитань у тесті: {questions.Count}.");

var list = new StringBuilder();
foreach (var question in questions)
    list.AppendLine($"  {question}");
Console.Write(list.ToString());

int total = 0;
int max = 0;

foreach (var question in questions)
{
    Console.WriteLine();
    Console.WriteLine(question.Text);
    Console.Write("Ваша відповідь: ");
    var attempt = Console.ReadLine() ?? "";

    int points = question.Score(attempt);
    total += points;
    max += question.MaxPoints;

    Console.WriteLine(points > 0
        ? $"Правильно. Бали: {points}."
        : $"Ні. Правильна відповідь: {question.CorrectAnswer}");
}

Console.WriteLine();
Console.WriteLine($"Підсумок: {total} з {max}.");   