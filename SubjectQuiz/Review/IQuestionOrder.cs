using SubjectQuiz.Questions;

namespace SubjectQuiz.Review;

/// <summary>У якому порядку показувати запитання.</summary>
public interface IQuestionOrder
{
    string Name { get; }
    List<Question> Order(List<Question> questions);
}