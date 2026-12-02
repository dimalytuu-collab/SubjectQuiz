using SubjectQuiz.Questions;

namespace SubjectQuiz.Storage;

internal static class QuestionFactory
{
    public static Question? Create(string kind) => kind switch
    {
        "single" => new SingleChoiceQuestion(),
        "multiple" => new MultipleChoiceQuestion(),
        "matching" => new MatchingQuestion(),
        _ => null
    };

    public static Question? FromRecord(QuestionRecord record)
    {
        var question = Create(record.Kind);
        if (question is null)
            return null;

        question.Id = record.Id;
        question.Text = record.Text;
        question.Topic = record.Topic;
        question.MaxPoints = record.MaxPoints;
        question.ReadData(record.Data);
        return question;
    }

    public static QuestionRecord ToRecord(Question question)
    {
        var record = new QuestionRecord
        {
            Id = question.Id,
            Kind = question.Kind,
            Text = question.Text,
            Topic = question.Topic,
            MaxPoints = question.MaxPoints
        };
        question.WriteData(record.Data);
        return record;
    }
}