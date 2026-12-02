using SubjectQuiz.Questions;
using SubjectQuiz.Review;
using SubjectQuiz.Storage;

namespace SubjectQuiz.Session;

/// <summary>
/// Ядро тесту. Не знає ані про консоль, ані про файли:
/// звідки брати запитання й у якому порядку — вирішують ті, кого йому передали.
/// </summary>
public class QuizSession
{
    private readonly IQuestionStorage storage;
    private readonly IQuestionOrder order;
    private readonly List<Question> needAttention = new();
    private QuizSummary summary = new(0, 0, 0);

    public QuizSession(IQuestionStorage storage, IQuestionOrder order)
    {
        this.storage = storage;
        this.order = order;
    }

    public string OrderName => order.Name;

    /// <summary>Запитання в порядку, який задала стратегія.</summary>
    public async Task<List<Question>> QuestionsAsync() =>
        order.Order(await storage.LoadAsync());

    /// <summary>Зараховує спробу й повертає отримані бали.</summary>
    public int Answer(Question question, string attempt)
    {
        var points = question.Score(attempt);
        summary += (points, question.MaxPoints);
        if (points < question.MaxPoints)
            needAttention.Add(question);
        return points;
    }

    /// <summary>Запитання, за які набрано не всі бали.</summary>
    public IReadOnlyList<Question> NeedAttention => needAttention;

    public QuizSummary Summary => summary;
}