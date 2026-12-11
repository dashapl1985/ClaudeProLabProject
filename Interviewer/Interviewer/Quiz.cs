namespace Interviewer;

public static class Quiz
{
	public static Dictionary<string, int> CreateScores(QuizContent content)
	{
		return content.Languages.ToDictionary(language => language.Id, _ => 0);
	}

	public static List<string> GetWinners(Dictionary<string, int> scores)
	{
		int max = scores.Values.Max();

		return scores.Where(pair => pair.Value == max).Select(pair => pair.Key).ToList();
	}

	public static (string Title, string Tagline) Describe(QuizContent content, List<string> winners)
	{
		if (winners.Count == 1)
		{
			LanguageProfile profile = content.GetLanguage(winners[0]);
			return ($"{profile.Emoji} {profile.Name}", profile.Tagline);
		}

		if (winners.Count == 2)
		{
			LanguageProfile first = content.GetLanguage(winners[0]);
			LanguageProfile second = content.GetLanguage(winners[1]);
			return ($"{first.Emoji}{second.Emoji} {first.Name}/{second.Name} HYBRID", content.GetHybridTagline(winners[0], winners[1]));
		}

		return ($"{content.Polyglot.Emoji} {content.Polyglot.Name}", content.Polyglot.Tagline);
	}
}
