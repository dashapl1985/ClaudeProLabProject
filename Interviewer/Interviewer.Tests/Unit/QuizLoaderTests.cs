namespace Interviewer.Tests.Unit;

public sealed class QuizLoaderTests : IDisposable
{
	private const string ValidQuiz = """
		{
		  "languages": [
		    { "id": "csharp", "name": "C#", "emoji": "C", "tagline": "csharp tagline" },
		    { "id": "python", "name": "Python", "emoji": "P", "tagline": "python tagline" }
		  ],
		  "polyglot": { "name": "Polyglot", "emoji": "G", "tagline": "polyglot tagline" },
		  "hybrids": [ { "languages": ["csharp", "python"], "tagline": "hybrid tagline" } ],
		  "questions": [
		    { "text": "Question", "answers": [
		      { "text": "First", "language": "csharp" },
		      { "text": "Second", "language": "python" } ] }
		  ]
		}
		""";

	private const string ValidKnowledge = """
		{
		  "ratings": [
		    { "minPercent": 0, "title": "{language} Newbie", "tagline": "newbie tagline" },
		    { "minPercent": 70, "title": "{language} Pro", "tagline": "pro tagline" }
		  ],
		  "languages": {
		    "csharp": [
		      { "text": "Question", "answers": [ { "text": "Right", "correct": true }, { "text": "Wrong" } ] }
		    ]
		  }
		}
		""";

	private readonly string directory = Directory.CreateTempSubdirectory("interviewer-tests-").FullName;

	public void Dispose()
	{
		Directory.Delete(directory, recursive: true);
	}

	[Fact]
	public void Load_MinimalValidContent_Succeeds()
	{
		WriteContent(ValidQuiz, ValidKnowledge);

		(QuizContent quiz, KnowledgeContent knowledge) = QuizLoader.Load(directory);

		Assert.Equal(2, quiz.Languages.Length);
		Assert.Equal(2, knowledge.Ratings.Length);
	}

	[Fact]
	public void Load_MissingFile_ThrowsWithFileName()
	{
		AssertLoadFails("quiz.json: file not found");
	}

	[Fact]
	public void Load_QuestionWithTwoAnswersForOneLanguage_Throws()
	{
		string quizJson = ValidQuiz.Replace("""{ "text": "Second", "language": "python" }""", """{ "text": "Second", "language": "csharp" }""");
		WriteContent(quizJson, ValidKnowledge);

		AssertLoadFails("quiz.json: question 1 has 2 answers for 'csharp', expected exactly 1");
	}

	[Fact]
	public void Load_MissingHybrid_Throws()
	{
		string quizJson = ValidQuiz
			.Replace("""{ "id": "python", """, """{ "id": "rust", "name": "Rust", "emoji": "R", "tagline": "rust tagline" }, { "id": "python", """)
			.Replace("""{ "text": "Second", """, """{ "text": "Third", "language": "rust" }, { "text": "Second", """);
		WriteContent(quizJson, ValidKnowledge);

		AssertLoadFails("quiz.json: missing hybrid for 'csharp' + 'rust'");
	}

	[Fact]
	public void Load_KnowledgeQuestionWithTwoCorrectAnswers_Throws()
	{
		WriteContent(ValidQuiz, ValidKnowledge.Replace("""{ "text": "Wrong" }""", """{ "text": "Wrong", "correct": true }"""));

		AssertLoadFails("knowledge.json: question 1 for 'csharp' has 2 correct answers, expected exactly 1");
	}

	[Fact]
	public void Load_KnowledgeForUnknownLanguage_Throws()
	{
		WriteContent(ValidQuiz, ValidKnowledge.Replace("\"csharp\": [", "\"cobol\": ["));

		AssertLoadFails("knowledge.json: unknown language 'cobol'");
	}

	[Fact]
	public void Load_RatingWithoutMinPercent_Throws()
	{
		WriteContent(ValidQuiz, ValidKnowledge.Replace("\"minPercent\": 70, ", string.Empty));

		AssertLoadFails("knowledge.json: invalid JSON");
	}

	[Fact]
	public void Load_NoRatingAtZeroPercent_Throws()
	{
		WriteContent(ValidQuiz, ValidKnowledge.Replace("\"minPercent\": 0,", "\"minPercent\": 10,"));

		AssertLoadFails("knowledge.json: a rating with minPercent 0 is required");
	}

	private void WriteContent(string quizJson, string knowledgeJson)
	{
		File.WriteAllText(Path.Combine(directory, QuizLoader.QuizFileName), quizJson);
		File.WriteAllText(Path.Combine(directory, QuizLoader.KnowledgeFileName), knowledgeJson);
	}

	private void AssertLoadFails(string expectedMessageStart)
	{
		QuizContentException exception = Assert.Throws<QuizContentException>(() => QuizLoader.Load(directory));

		Assert.StartsWith(expectedMessageStart, exception.Message);
	}
}
