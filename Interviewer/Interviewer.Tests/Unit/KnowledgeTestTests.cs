namespace Interviewer.Tests.Unit;

public class KnowledgeTestTests
{
	private static readonly KnowledgeContent Content = new(
		[
			new Rating(0, "{language} Newbie", "newbie tagline"),
			new Rating(70, "{language} Pro", "Ship {language}"),
			new Rating(100, "{language} Guru", "guru tagline"),
		],
		[]);

	private static readonly LanguageProfile Language = new("csharp", "C#", "C", "csharp tagline");

	[Theory]
	[InlineData(0, 3, 0)]
	[InlineData(2, 3, 66)]
	[InlineData(3, 3, 100)]
	public void GetPercent_RoundsDown(int score, int total, int expectedPercent)
	{
		Assert.Equal(expectedPercent, KnowledgeTest.GetPercent(score, total));
	}

	[Theory]
	[InlineData(0, "C# Newbie")]
	[InlineData(69, "C# Newbie")]
	[InlineData(70, "C# Pro")]
	[InlineData(99, "C# Pro")]
	[InlineData(100, "C# Guru")]
	public void Describe_PicksHighestRatingAtOrBelowPercent(int percent, string expectedTitle)
	{
		(string title, _) = KnowledgeTest.Describe(Content, Language, percent);

		Assert.Equal(expectedTitle, title);
	}

	[Fact]
	public void Describe_ReplacesLanguagePlaceholderInTagline()
	{
		(_, string tagline) = KnowledgeTest.Describe(Content, Language, 80);

		Assert.Equal("Ship C#", tagline);
	}

	[Fact]
	public void GetCorrectAnswer_ReturnsTheAnswerFlaggedCorrect()
	{
		var question = new KnowledgeQuestion("question", [new KnowledgeAnswer("wrong", false), new KnowledgeAnswer("right", true)]);

		Assert.Equal("right", KnowledgeTest.GetCorrectAnswer(question).Text);
	}
}
