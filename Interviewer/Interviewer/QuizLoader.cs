using System.Text.Json;

namespace Interviewer;

public class QuizContentException(string message) : Exception(message);

public static class QuizLoader
{
	public const string QuizFileName = "quiz.json";
	public const string KnowledgeFileName = "knowledge.json";

	private const string DataDirectoryName = "Data";
	private const int MinKnowledgeAnswers = 2;
	private const int MaxKnowledgeAnswers = 6;

	private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

	public static (QuizContent Quiz, KnowledgeContent Knowledge) Load()
	{
		return Load(Path.Combine(AppContext.BaseDirectory, DataDirectoryName));
	}

	public static (QuizContent Quiz, KnowledgeContent Knowledge) Load(string directory)
	{
		QuizContent quiz = Read<QuizContent>(directory, QuizFileName);
		Validate(quiz);

		KnowledgeContent knowledge = Read<KnowledgeContent>(directory, KnowledgeFileName);
		ValidateKnowledge(knowledge, quiz.Languages.Select(language => language.Id).ToArray());

		return (quiz, knowledge);
	}

	private static T Read<T>(string directory, string fileName) where T : class
	{
		string path = Path.Combine(directory, fileName);
		if (!File.Exists(path))
			throw new QuizContentException($"{fileName}: file not found at {path}");

		T? content;
		try
		{
			content = JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options);
		}
		catch (JsonException exception)
		{
			throw new QuizContentException($"{fileName}: invalid JSON - {exception.Message}");
		}

		return content ?? throw new QuizContentException($"{fileName}: file is empty");
	}

	private static void Validate(QuizContent content)
	{
		if (content.Languages is null || content.Languages.Length < 2)
			throw Error("at least 2 languages are required");
		if (content.Languages.Any(language => language is null || string.IsNullOrWhiteSpace(language.Id)
			|| language.Name is null || language.Emoji is null || language.Tagline is null))
		{
			throw Error("every language needs id, name, emoji and tagline");
		}

		string[] ids = content.Languages.Select(language => language.Id).ToArray();
		string? duplicate = ids.GroupBy(id => id).FirstOrDefault(group => group.Count() > 1)?.Key;
		if (duplicate is not null)
			throw Error($"duplicate language id '{duplicate}'");

		if (content.Polyglot?.Name is null || content.Polyglot.Emoji is null || content.Polyglot.Tagline is null)
			throw Error("polyglot needs name, emoji and tagline");

		if (content.Questions is null || content.Questions.Length < 1)
			throw Error("at least 1 question is required");

		for (int i = 0; i < content.Questions.Length; i++)
			ValidateQuestion(content.Questions[i], i + 1, ids);

		ValidateHybrids(content.Hybrids, ids);
	}

	private static void ValidateQuestion(Question question, int number, string[] ids)
	{
		if (question?.Text is null || question.Answers is null || question.Answers.Any(answer => answer?.Text is null || answer.Language is null))
			throw Error($"question {number} needs text and answers with text and language");

		foreach (string unknown in question.Answers.Select(answer => answer.Language).Except(ids))
			throw Error($"question {number} uses unknown language '{unknown}'");

		foreach (string id in ids)
		{
			int count = question.Answers.Count(answer => answer.Language == id);
			if (count != 1)
				throw Error($"question {number} has {count} answers for '{id}', expected exactly 1");
		}
	}

	private static void ValidateHybrids(Hybrid[] hybrids, string[] ids)
	{
		if (hybrids is null || hybrids.Any(hybrid => hybrid?.Languages is null || hybrid.Tagline is null || hybrid.Languages.Length != 2))
			throw Error("every hybrid needs exactly 2 languages and a tagline");

		var seen = new List<HashSet<string>>();
		foreach (Hybrid hybrid in hybrids)
		{
			var pair = new HashSet<string>(hybrid.Languages);
			if (pair.Count != 2 || !pair.IsSubsetOf(ids))
				throw Error($"hybrid [{string.Join(", ", hybrid.Languages)}] must be two different known languages");
			if (seen.Any(other => other.SetEquals(pair)))
				throw Error($"duplicate hybrid [{string.Join(", ", hybrid.Languages)}]");
			seen.Add(pair);
		}

		for (int i = 0; i < ids.Length; i++)
		{
			for (int j = i + 1; j < ids.Length; j++)
			{
				if (!seen.Any(pair => pair.Contains(ids[i]) && pair.Contains(ids[j])))
					throw Error($"missing hybrid for '{ids[i]}' + '{ids[j]}'");
			}
		}
	}

	private static void ValidateKnowledge(KnowledgeContent content, string[] ids)
	{
		ValidateRatings(content.Ratings);

		if (content.Languages is null || content.Languages.Count < 1)
			throw KnowledgeError("at least 1 language with questions is required");

		foreach ((string id, KnowledgeQuestion[] questions) in content.Languages)
		{
			if (!ids.Contains(id))
				throw KnowledgeError($"unknown language '{id}', expected one of the ids in {QuizFileName}");
			if (questions is null || questions.Length < 1)
				throw KnowledgeError($"'{id}' needs at least 1 question");

			for (int i = 0; i < questions.Length; i++)
				ValidateKnowledgeQuestion(questions[i], i + 1, id);
		}
	}

	private static void ValidateKnowledgeQuestion(KnowledgeQuestion question, int number, string id)
	{
		if (question?.Text is null || question.Answers is null || question.Answers.Any(answer => answer?.Text is null))
			throw KnowledgeError($"question {number} for '{id}' needs text and answers with text");
		if (question.Answers.Length < MinKnowledgeAnswers || question.Answers.Length > MaxKnowledgeAnswers)
			throw KnowledgeError($"question {number} for '{id}' has {question.Answers.Length} answers, expected {MinKnowledgeAnswers}-{MaxKnowledgeAnswers}");

		int correct = question.Answers.Count(answer => answer.Correct);
		if (correct != 1)
			throw KnowledgeError($"question {number} for '{id}' has {correct} correct answers, expected exactly 1");
	}

	private static void ValidateRatings(Rating[] ratings)
	{
		if (ratings is null || ratings.Length < 1)
			throw KnowledgeError("at least 1 rating is required");
		if (ratings.Any(rating => rating?.Title is null || rating.Tagline is null))
			throw KnowledgeError("every rating needs title and tagline");

		Rating? outOfRange = ratings.FirstOrDefault(rating => rating.MinPercent < 0 || rating.MinPercent > 100);
		if (outOfRange is not null)
			throw KnowledgeError($"rating '{outOfRange.Title}' has minPercent {outOfRange.MinPercent}, expected 0-100");

		int? duplicate = ratings.GroupBy(rating => rating.MinPercent).FirstOrDefault(group => group.Count() > 1)?.Key;
		if (duplicate is not null)
			throw KnowledgeError($"duplicate rating for minPercent {duplicate}");

		if (!ratings.Any(rating => rating.MinPercent == 0))
			throw KnowledgeError("a rating with minPercent 0 is required");
	}

	private static QuizContentException Error(string message)
	{
		return new QuizContentException($"{QuizFileName}: {message}");
	}

	private static QuizContentException KnowledgeError(string message)
	{
		return new QuizContentException($"{KnowledgeFileName}: {message}");
	}
}
