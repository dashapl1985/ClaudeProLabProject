using System.Text;
using Interviewer;

Console.OutputEncoding = Encoding.UTF8;

QuizContent quiz;
KnowledgeContent knowledge;
try
{
	(quiz, knowledge) = QuizLoader.Load();
}
catch (QuizContentException exception)
{
	Console.Error.WriteLine($"Cannot start the quiz: {exception.Message}");
	return 1;
}

do
{
	if (!Console.IsOutputRedirected)
		Console.Clear();
	Console.WriteLine("=== Interviewer ===\n");
	Console.WriteLine("  1) Which programming language are you?");
	Console.WriteLine("  2) Test your knowledge");

	if (ReadChoice(2) == 1)
		RunPersonalityQuiz(quiz);
	else
		RunKnowledgeTest(quiz, knowledge);

	Console.Write("\nPlay again? (y/n) ");
}
while (Console.ReadLine()?.Trim().ToLowerInvariant() == "y");

return 0;

static void RunPersonalityQuiz(QuizContent content)
{
	if (!Console.IsOutputRedirected)
		Console.Clear();
	ConsoleStyle.WriteBold("=== Which programming language are you? ===\n", ConsoleColor.Cyan);

	Dictionary<string, int> scores = Quiz.CreateScores(content);

	for (int i = 0; i < content.Questions.Length; i++)
	{
		Question question = content.Questions[i];
		Answer[] answers = question.Answers.OrderBy(_ => Random.Shared.Next()).ToArray();

		ConsoleStyle.WriteBold($"Q{i + 1}/{content.Questions.Length}: {question.Text}", ConsoleColor.Cyan);
		for (int j = 0; j < answers.Length; j++)
			Console.WriteLine($"  {j + 1}) {answers[j].Text}");

		int choice = ReadChoice(answers.Length);
		scores[answers[choice - 1].Language]++;
		Console.WriteLine();
	}

	Console.WriteLine("Your results:");
	foreach ((string language, int score) in scores.OrderByDescending(pair => pair.Value))
	{
		string bar = new string('█', score * 3).PadRight(content.Questions.Length * 3);
		Console.WriteLine($"  {content.GetLanguage(language).Name,-11}{bar} {score}");
	}

	(string title, string tagline) = Quiz.Describe(content, Quiz.GetWinners(scores));
	Console.WriteLine();
	ConsoleStyle.WriteBold($"You are {title}!");
	ConsoleStyle.WriteDim($"\"{tagline}\"");
}

static void RunKnowledgeTest(QuizContent quiz, KnowledgeContent knowledge)
{
	LanguageProfile[] languages = quiz.Languages.Where(language => knowledge.Languages.ContainsKey(language.Id)).ToArray();

	Console.WriteLine("\nPick a language:");
	for (int i = 0; i < languages.Length; i++)
		Console.WriteLine($"  {i + 1}) {languages[i].Emoji} {languages[i].Name}");
	LanguageProfile language = languages[ReadChoice(languages.Length) - 1];

	if (!Console.IsOutputRedirected)
		Console.Clear();
	ConsoleStyle.WriteBold($"=== {language.Emoji} {language.Name} knowledge test ===\n", ConsoleColor.Yellow);

	KnowledgeQuestion[] questions = knowledge.Languages[language.Id].OrderBy(_ => Random.Shared.Next()).ToArray();
	var picks = new KnowledgeAnswer[questions.Length];

	for (int i = 0; i < questions.Length; i++)
	{
		KnowledgeAnswer[] answers = questions[i].Answers.OrderBy(_ => Random.Shared.Next()).ToArray();

		ConsoleStyle.WriteBold($"Q{i + 1}/{questions.Length}: {questions[i].Text}", ConsoleColor.Yellow);
		for (int j = 0; j < answers.Length; j++)
			Console.WriteLine($"  {j + 1}) {answers[j].Text}");

		picks[i] = answers[ReadChoice(answers.Length) - 1];
		Console.WriteLine();
	}

	Console.WriteLine("Review:");
	for (int i = 0; i < questions.Length; i++)
	{
		Console.ForegroundColor = picks[i].Correct ? ConsoleColor.Green : ConsoleColor.Red;
		Console.Write(picks[i].Correct ? "  ✔ " : "  ✘ ");
		Console.ResetColor();
		Console.WriteLine(questions[i].Text);
		Console.WriteLine($"      Your answer:    {picks[i].Text}");
		if (!picks[i].Correct)
			Console.WriteLine($"      Correct answer: {KnowledgeTest.GetCorrectAnswer(questions[i]).Text}");
	}

	int score = picks.Count(answer => answer.Correct);
	int percent = KnowledgeTest.GetPercent(score, questions.Length);
	(string title, string tagline) = KnowledgeTest.Describe(knowledge, language, percent);
	Console.WriteLine($"\nScore: {score}/{questions.Length} ({percent}%)");
	ConsoleStyle.WriteBold($"You are {language.Emoji} {title}!");
	ConsoleStyle.WriteDim($"\"{tagline}\"");
}

static int ReadChoice(int max)
{
	while (true)
	{
		Console.Write("> ");
		string? input = Console.ReadLine();
		if (input is null)
		{
			Console.Error.WriteLine("\nInput ended before the quiz was finished.");
			Environment.Exit(1);
		}

		if (int.TryParse(input, out int choice) && choice >= 1 && choice <= max)
			return choice;

		Console.WriteLine($"Pick 1-{max}.");
	}
}
