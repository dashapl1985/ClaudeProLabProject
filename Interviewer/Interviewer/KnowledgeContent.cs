using System.Text.Json.Serialization;

namespace Interviewer;

public record KnowledgeAnswer(string Text, bool Correct);

public record KnowledgeQuestion(string Text, KnowledgeAnswer[] Answers);

public record Rating([property: JsonRequired] int MinPercent, string Title, string Tagline);

public record KnowledgeContent(Rating[] Ratings, Dictionary<string, KnowledgeQuestion[]> Languages);
