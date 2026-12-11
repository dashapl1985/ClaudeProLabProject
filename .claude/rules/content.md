---
paths:
  - "Interviewer/Interviewer/Data/**"
  - "Interviewer/Interviewer/QuizLoader.cs"
  - "Interviewer/Interviewer/QuizContent.cs"
  - "Interviewer/Interviewer/KnowledgeContent.cs"
---

# Quiz content (`Data/quiz.json`, `Data/knowledge.json`)

## Editing

- Edit the files in `Interviewer/Interviewer/Data/` and rebuild. The app reads the copies in the build output's `Data/`; editing those under `bin/` has no effect.
- Changing the JSON format → update README's "Editing the content" table in the same change.
- Changing a question count → keep README's "answer 7 multiple-choice questions" and CLAUDE.md's smoke-test `printf` (one answer per question) in sync.

## Invariants (validated by `QuizLoader`)

Any violation exits with code 1 and a message prefixed by the file name; no silent fallback.

- `quiz.json`: at least 2 languages, a `polyglot` with name/emoji/tagline, and at least 1 question.
- Every question has exactly one answer per language. Adding a language means a `languages` entry, an answer in every question, and a `hybrids` entry for each pair with the existing languages.
- The order of the `languages` array is canonical: it sets hybrid title order (`C#/Python`) and tie order.
- `knowledge.json` keys must be language ids from `quiz.json`; only languages with questions are offered, in `quiz.json` order. Each language needs 1+ questions, each question 2-6 answers with exactly one correct.
- Ratings need one tier at `minPercent: 0`, no duplicate thresholds, values 0-100.

## Authoring conventions

- Personality answers are everyday choices that wink at their language's culture or a well-known trait (Rust: "Every item has exactly one owner"), not technical facts. Answers within a question have similar length and tone so none stands out.
- Knowledge questions have exactly 4 answers: one unambiguously correct for the language's current stable version and three plausible misconceptions. No joke or "all of the above" answers; similar lengths, so the longest answer isn't a tell.
- A new language in `quiz.json` gets its knowledge questions in `knowledge.json` in the same change, so both modes cover the same languages. The loader allows a language without them; that's for drafting, not for shipping.
