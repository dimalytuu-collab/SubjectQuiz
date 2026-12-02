# SubjectQuiz

Тема проєкту: «Тест із предмета» — навчальний застосунок на .NET 10, який дає змогу складати тести з трьома видами запитань і підраховувати бали за спробу.

## Задум

Застосунок створюється як набір лабораторних робіт: ядро з логікою тесту не залежить від способу взаємодії з користувачем, тож згодом його підключать до консольної та віконної оболонок.

## Основний тип і різновиди

- `Question` — основний тип (запитання тесту);
- `SingleChoiceQuestion` — одна правильна відповідь;
- `MultipleChoiceQuestion` — кілька правильних відповідей;
- `MatchingQuestion` — запитання на відповідність;
- спільна дія — `Score(attempt)`: нарахувати бали за спробу.

## Як запустити

Потрібен .NET SDK версії 10.

    cd SubjectQuiz
    dotnet run

## Стан робіт

- ЛР 1: консольний застосунок, виводить назву проєкту й операційну систему.
## Карта назв

| Роль у кістяку | У прикладі | Ваш варіант |
|---|---|---|
| Основний тип | Card | Question |
| Різновид 1 | OpenAnswerCard | SingleChoiceQuestion |
| Різновид 2 | ChoiceCard | MultipleChoiceQuestion |
| Різновид 3 | NumericCard | MatchingQuestion |
| Спільна дія | Check(given) | Score(attempt) |
| Набір записів | List<Card> deck | List<Question> questions |
| Сховище | ICardStorage | IQuestionStorage |
| Порядок перебору | IReviewStrategy | IQuestionOrder |
| Підсумок | SessionSummary | QuizSummary |
| Різновид 4 (ЛР 8) | TrueFalseCard | TrueFalseQuestion |
- ЛР 4: інтерфейси `IQuestionStorage` та `IQuestionOrder`, ядро `QuizSession`, які не залежать від консолі.
# Kuzminchuk.SubjectQuiz.Core

Ядро застосунку «Тест із предмета»: запитання трьох видів (одна правильна відповідь, кілька правильних, на відповідність), сховище у форматі JSON, порядок перебору й підсумок.