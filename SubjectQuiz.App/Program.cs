using SubjectQuiz.Questions;
using SubjectQuiz.Review;
using SubjectQuiz.Session;
using SubjectQuiz.Storage;
using Spectre.Console;

Console.OutputEncoding = System.Text.Encoding.UTF8;

AnsiConsole.Write(new Rule("[bold]Тест із предмета[/]")
{
    Justification = Justify.Left
});

var file = Path.Combine(AppContext.BaseDirectory, "data", "quiz.json");
var storage = new JsonQuestionStorage(file);

try
{
    // Ознака першого запуску — відсутній файл, а не порожній перелік (ЛР 5).
    if (!File.Exists(storage.FilePath))
    {
        await storage.SaveAsync(SampleQuestionStorage.Questions());
        AnsiConsole.MarkupLineInterpolated(
            $"[grey]Створено зразковий тест: {storage.FilePath}[/]");
    }

    var session = new QuizSession(storage, new ShuffleOrder());
    var ordered = await session.QuestionsAsync();

    AnsiConsole.MarkupLineInterpolated(
        $"Запитань: [bold]{ordered.Count}[/], порядок: {session.OrderName}.");

    for (var i = 0; i < ordered.Count; i++)
    {
        var question = ordered[i];

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Panel(new Text(question.Text))
        {
            Header = new PanelHeader(
                $"{i + 1} з {ordered.Count} · {Markup.Escape(question.Topic)} · балів: {question.MaxPoints}"),
            Border = BoxBorder.Rounded,
            Expand = true
        });

        var attempt = Ask(question);

        // Бали рахує ядро. Оболонка лише обирає колір.
        var points = session.Answer(question, attempt);
        if (points == question.MaxPoints)
            AnsiConsole.MarkupLineInterpolated($"[green]✓ Правильно. Бали: {points}.[/]");
        else
            AnsiConsole.MarkupLineInterpolated(
                $"[red]✗ Бали: {points} з {question.MaxPoints}.[/] Відповідь: [bold]{question.CorrectAnswer}[/]");
    }

    ShowSummary(session);
    return 0;
}
catch (QuestionStorageException ex)
{
    AnsiConsole.MarkupLineInterpolated($"[red]{ex.Message}[/]");
    AnsiConsole.MarkupLine("Виправте або видаліть файл тесту.");
    return 1;
}

// Вибір стрілками — лише для запитань зі списком і лише в інтерактивному
// терміналі з ANSI. Інакше читаємо рядок.
string Ask(Question question)
{
    var capabilities = AnsiConsole.Profile.Capabilities;

    // Введення з файлу чи каналу: натискань клавіш не буде.
    var interactive = capabilities.Interactive && !Console.IsInputRedirected;
    var canSelect = interactive && capabilities.Ansi;

    if (canSelect)
    {
        switch (question)
        {
            case SingleChoiceQuestion single when single.Options.Count > 0:
            {
                var number = AnsiConsole.Prompt(
                    new SelectionPrompt<int>()
                        .Title(Markup.Escape(single.Prompt))
                        .AddChoices(Enumerable.Range(1, single.Options.Count))
                        .UseConverter(n => Markup.Escape($"{n}. {single[n]}")));

                // Меню після вибору зникає — лишаємо слід, що саме обрано.
                AnsiConsole.MarkupLineInterpolated(
                    $"{single.Prompt}: [blue]{number}. {single[number]}[/]");
                return number.ToString();
            }

            case MultipleChoiceQuestion multiple when multiple.Options.Count > 0:
            {
                var chosen = AnsiConsole.Prompt(
                    new MultiSelectionPrompt<int>()
                        .Title(Markup.Escape(multiple.Prompt))
                        .NotRequired()
                        .InstructionsText("[grey](пробіл — позначити, Enter — підтвердити)[/]")
                        .AddChoices(Enumerable.Range(1, multiple.Options.Count))
                        .UseConverter(n => Markup.Escape($"{n}. {multiple.Options[n - 1]}")));

                var text = string.Join(", ", chosen);
                AnsiConsole.MarkupLineInterpolated($"{multiple.Prompt}: [blue]{text}[/]");
                return text;
            }

            case MatchingQuestion matching
                when matching.Left.Count > 0 && matching.Right.Count > 0:
            {
                var pairs = new List<int>();
                for (var i = 0; i < matching.Left.Count; i++)
                {
                    pairs.Add(AnsiConsole.Prompt(
                        new SelectionPrompt<int>()
                            .Title(Markup.Escape($"{i + 1}. {matching.Left[i]} →"))
                            .AddChoices(Enumerable.Range(1, matching.Right.Count))
                            .UseConverter(n => Markup.Escape($"{n}. {matching.Right[n - 1]}"))));
                }

                var text = string.Join(", ", pairs);
                AnsiConsole.MarkupLineInterpolated($"{matching.Prompt}: [blue]{text}[/]");
                return text;
            }
        }
    }

    // Запасний шлях: варіанти друкуємо списком (new Text — без розбору розмітки).
    if (question.Details != "")
    {
        AnsiConsole.Write(new Text(question.Details));
        AnsiConsole.WriteLine();
    }

    if (!interactive)
    {
        AnsiConsole.Markup($"{Markup.Escape(question.Prompt)}: ");
        return Console.ReadLine() ?? "";
    }

    var prompt = new TextPrompt<string>($"{Markup.Escape(question.Prompt)}:");
    return AnsiConsole.Prompt(prompt.AllowEmpty());
}

void ShowSummary(QuizSession session)
{
    var result = session.Summary;

    AnsiConsole.WriteLine();
    AnsiConsole.Write(new Rule("[bold]Підсумок[/]")
    {
        Justification = Justify.Left
    });
    AnsiConsole.MarkupLineInterpolated(
        $"[green]{result.Points}[/] з {result.MaxPoints} балів ({result.Percent:F0}%), запитань: {result.Asked}");

    if (session.NeedAttention.Count == 0)
        return;

    var table = new Table { Border = TableBorder.Rounded };
    table.AddColumn("Повторити варто");
    table.AddColumn("Правильна відповідь");
    foreach (var question in session.NeedAttention)
        table.AddRow(new Text(question.Text), new Text(question.CorrectAnswer));

    AnsiConsole.WriteLine();
    AnsiConsole.Write(table);
}