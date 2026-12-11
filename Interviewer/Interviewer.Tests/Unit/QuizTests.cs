namespace Interviewer.Tests.Unit;

public class QuizTests
{
	private static readonly QuizContent Content = new(
		[
			new LanguageProfile("csharp", "C#", "C", "csharp tagline"),
			new LanguageProfile("python", "Python", "P", "python tagline"),
			new LanguageProfile("rust", "Rust", "R", "rust tagline"),
		],
		new Profile("Polyglot", "G", "polyglot tagline"),
		[
			new Hybrid(["csharp", "python"], "csharp python tagline"),
			new Hybrid(["python", "rust"], "python rust tagline"),
			new Hybrid(["rust", "csharp"], "rust csharp tagline"),
		],
		[]);

	[Fact]
	public void CreateScores_StartsEveryLanguageAtZeroInCanonicalOrder()
	{
		Dictionary<string, int> scores = Quiz.CreateScores(Content);

		Assert.Equal(["csharp", "python", "rust"], scores.Keys);
		Assert.All(scores.Values, score => Assert.Equal(0, score));
	}

	[Fact]
	public void GetWinners_ReturnsAllLanguagesWithTheMaxScoreInCanonicalOrder()
	{
		var scores = new Dictionary<string, int> { ["csharp"] = 2, ["python"] = 1, ["rust"] = 2 };

		List<string> winners = Quiz.GetWinners(scores);

		Assert.Equal(["csharp", "rust"], winners);
	}

	[Fact]
	public void Describe_SingleWinner_ReturnsThatLanguageProfile()
	{
		(string title, string tagline) = Quiz.Describe(Content, ["python"]);

		Assert.Equal("P Python", title);
		Assert.Equal("python tagline", tagline);
	}

	[Fact]
	public void Describe_TwoWinners_ReturnsHybridRegardlessOfPairOrderInJson()
	{
		(string title, string tagline) = Quiz.Describe(Content, ["csharp", "rust"]);

		Assert.Equal("CR C#/Rust HYBRID", title);
		Assert.Equal("rust csharp tagline", tagline);
	}

	[Fact]
	public void Describe_ThreeWinners_ReturnsPolyglot()
	{
		(string title, string tagline) = Quiz.Describe(Content, ["csharp", "python", "rust"]);

		Assert.Equal("G Polyglot", title);
		Assert.Equal("polyglot tagline", tagline);
	}
}
