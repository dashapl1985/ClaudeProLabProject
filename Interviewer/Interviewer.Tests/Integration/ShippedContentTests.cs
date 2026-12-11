namespace Interviewer.Tests.Integration;

public class ShippedContentTests
{
	[Fact]
	public void Load_ShippedContent_IsValid()
	{
		(QuizContent quiz, KnowledgeContent knowledge) = QuizLoader.Load();

		Assert.NotEmpty(quiz.Questions);
		Assert.NotEmpty(knowledge.Languages);
	}
}
