using SubjectQuiz.Questions;

namespace SubjectQuiz.Review;

/// <summary>Показує запитання в тому порядку, у якому вони лежать.</summary>
public class SequentialOrder : IQuestionOrder
{
    public string Name => "послідовно";

    public List<Question> Order(List<Question> questions) => new(questions);
}