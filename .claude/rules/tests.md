---
paths:
  - "Interviewer/Interviewer.Tests/**"
---

# Tests

## Layout

- `Unit/` (namespace `Interviewer.Tests.Unit`): tests of code logic with controlled inputs.
  - `QuizTests` / `KnowledgeTestTests`: scoring and result logic. They build `QuizContent` / `KnowledgeContent` in code.
  - `QuizLoaderTests`: validation rules. Each case writes JSON to a temp dir and asserts the error message.
- `Integration/` (namespace `Interviewer.Tests.Integration`): checks against the real shipped files.
  - `ShippedContentTests`: calls `QuizLoader.Load()`, the same call the app makes, which reads `quiz.json` / `knowledge.json` from `Data/` in the build output.
- The namespace matches the folder. Put a new test in `Unit/` unless it depends on the shipped JSON content; then it goes in `Integration/`.

## Running

- All tests: `dotnet test Interviewer/Interviewer.slnx` (required before calling work done).
- Unit tests only, for quick iteration: `dotnet test Interviewer/Interviewer.slnx --filter "FullyQualifiedName~Interviewer.Tests.Unit"`.
- Integration tests only: `dotnet test Interviewer/Interviewer.slnx --filter "FullyQualifiedName~Interviewer.Tests.Integration"`.
