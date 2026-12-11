# CLAUDE.md

**Interviewer** is a C# console app with two modes: a fun "Which programming language are you?" personality quiz, and a multiple-choice knowledge test for a chosen language that gives a rating.

## Repository layout

- `Interviewer/` is the .NET solution (app + tests).
- `README.md` is the user-facing doc (modes, run/test commands, how to edit the JSON content). Update it in the same change when you alter gameplay, commands, rating tiers or the JSON format.
- `.github/workflows/claude-review.yml` runs an automated Claude review on pull requests.

## Interviewer (C# / .NET 10 console app)

Solution: `Interviewer/Interviewer.slnx` with the app (`Interviewer/Interviewer/`, `net10.0`, nullable enabled) and xUnit tests (`Interviewer/Interviewer.Tests/`, split into `Unit/` and `Integration/` folders).

- Run: `dotnet run --project Interviewer/Interviewer` (from the repo root)
- Build: `dotnet build Interviewer/Interviewer.slnx`. Analyzers and code style (`Interviewer/.editorconfig`, `Interviewer/Directory.Build.props`) run in the build with warnings as errors, so a style violation fails the build. Fix the code; don't suppress the rule.
- Test: `dotnet test Interviewer/Interviewer.slnx`. Test layout and conventions are in `.claude/rules/tests.md`.
- New functionality must come with tests in the same change: new scoring or result logic → unit tests in `Unit/QuizTests`/`Unit/KnowledgeTestTests`; new validation rule → a `Unit/QuizLoaderTests` case asserting the error message; bug fix → a test that fails without the fix. Keep logic out of `Program.cs` so it stays testable.
- Answers and knowledge questions are shuffled each run, so output can't be asserted on specific results.
- Exit codes: 1 if a JSON file is invalid (`Cannot start the quiz: …` on stderr) or if stdin ends at a menu/quiz prompt; 0 if stdin ends at "Play again?".
- `Console.Clear()` and the ANSI bold/dim codes are skipped when output is redirected, so piped output is plain text.

### Data flow

The two JSON files in `Interviewer/Interviewer/Data/` hold all content and no code needs to change to edit questions. `quiz.json` drives the personality quiz and is also the language registry (ids, names, emojis) that the knowledge test reuses. `knowledge.json` holds only knowledge questions and rating tiers.

1. **Startup:** `QuizLoader.Load()` reads both files from `Data/` in the build output (copied there on build), deserializes them into `QuizContent` and `KnowledgeContent` and validates them. Any error → message + exit code 1.
2. **Personality quiz:** each `Answer` carries a `language` id instead of a correct flag. `scores` starts at 0 per language id (`Quiz.CreateScores`), answers are shuffled for display, and picking one does `scores[answer.Language]++`. After the last question, `Quiz.GetWinners` takes all ids with the max score and `Quiz.Describe` maps them to a result: 1 → that language's profile, 2 → hybrid looked up by the unordered pair in `hybrids`, 3+ → `polyglot`.
3. **Knowledge test:** the menu lists `quiz.json` languages that have a key in `knowledge.json`. That language's questions are shuffled, then each question's answers are shuffled, and the picked `KnowledgeAnswer` is stored. The answer's own `correct` flag decides right/wrong. The review shows the correct answer for misses. `score * 100 / total` (rounded down) selects the highest rating with `minPercent` ≤ percent, and `{language}` in its title/tagline is replaced with the language name.

Because matching is by `language` id or `correct` flag, never by position, shuffling is safe and answer order in the JSON doesn't matter.

### Invariants to keep when editing

- Content rules for `quiz.json`/`knowledge.json` (what `QuizLoader` validates, plus authoring conventions) are in `.claude/rules/content.md`.
- The results bar is `score * 3` blocks padded to `Questions.Length * 3` chars, so it scales with the question count.
- Mode colors: personality quiz Cyan, knowledge test Yellow, review ✔/✘ Green/Red. Bold/dim go through `ConsoleStyle`, which skips the ANSI codes when output is redirected.
