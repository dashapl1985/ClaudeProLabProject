namespace Interviewer;

public record LanguageProfile(string Id, string Name, string Emoji, string Tagline);

public record Profile(string Name, string Emoji, string Tagline);

public record Hybrid(string[] Languages, string Tagline);

public record Answer(string Text, string Language);

public record Question(string Text, Answer[] Answers);

public record QuizContent(LanguageProfile[] Languages, Profile Polyglot, Hybrid[] Hybrids, Question[] Questions)
{
	public LanguageProfile GetLanguage(string id)
	{
		return Languages.First(language => language.Id == id);
	}

	public string GetHybridTagline(string first, string second)
	{
		var pair = new HashSet<string> { first, second };

		return Hybrids.First(hybrid => pair.SetEquals(hybrid.Languages)).Tagline;
	}
}
