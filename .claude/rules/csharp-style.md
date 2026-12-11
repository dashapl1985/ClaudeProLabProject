---
paths:
  - "**/*.cs"
---

# C# conventions

- Tabs for indentation, Allman braces, file-scoped namespace (`namespace Interviewer;`).
- No comments. Carry intent in names; enforce content rules in `QuizLoader` validation, not in prose.
- Lambda parameters are descriptive (`language => language.Id`), never single letters; `_` only for an ignored parameter.
- Locals and parameters are named for what they hold (`exception`, not `ex`; `profile`, not `p`); no placeholder names like `data`, `result`, `temp` for a typed value.
- Paired parameters use role prefixes, not numeric suffixes: `first`/`second`, `from`/`to`, `current`/`previous`.
- Explicit types for locals (`int max`, `Answer[] answers`); `var` only when the right side is a `new` expression.
- Methods are PascalCase and verb-first (`GetWinners`, `CreateScores`).
- One top-level type per file, except the JSON-shape records, which stay grouped per JSON file (`QuizContent.cs`, `KnowledgeContent.cs`).
- Methods are synchronous unless they actually `await`.
- User-visible content (questions, taglines, rating thresholds) lives in the JSON files, not in C# literals.
- Scoring stays in `Quiz` / `KnowledgeTest` as pure static methods; console I/O stays in `Program.cs` / `ConsoleStyle.cs`.
