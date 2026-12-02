using SubjectQuiz.Questions;

namespace SubjectQuiz.Storage;

public class SampleQuestionStorage : IQuestionStorage
{
    public List<Question> Load() => Questions();

    /// <summary>Зразкові записи. Статичний метод: вони знадобляться
    /// й тому, хто до сховища не звертається.</summary>
    public static List<Question> Questions() => new()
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
}