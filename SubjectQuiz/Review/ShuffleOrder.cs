using SubjectQuiz.Questions;

namespace SubjectQuiz.Review;

/// <summary>Перемішує запитання випадково.</summary>
public class ShuffleOrder : IQuestionOrder
{
    private readonly Random random;

    public ShuffleOrder() : this(Random.Shared) { }

    public ShuffleOrder(Random random) => this.random = random;

    public string Name => "перемішано";

    public List<Question> Order(List<Question> questions)
    {
        var copy = new List<Question>(questions);

        // Перемішування Фішера – Йетса: з кінця до початку міняємо
        // поточний елемент із випадковим із тих, що лишилися лівіше.
        for (var i = copy.Count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (copy[i], copy[j]) = (copy[j], copy[i]);
        }
        return copy;
    }
}