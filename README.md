# Interviewer

A C# console app with two modes:

- **Which programming language are you?** A 7-question personality quiz. Each answer adds a point to one language (C#, Python, JavaScript or Rust). The top scorer is your result; a two-way tie makes you a hybrid (e.g. *C#/Rust HYBRID*), and a tie between three or more makes you a *Polyglot*.
- **Test your knowledge.** Pick a language and answer 7 multiple-choice questions. You get a review of every answer (with the correct one for misses), your score as a percentage, and a rating: Newbie (0%+), Apprentice (40%+), Pro (70%+) or Guru (100%).

Answer options are shuffled on every run, and so is the order of knowledge questions. After each round you can play again or quit.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run

From the repo root:

```bash
dotnet run --project Interviewer/Interviewer
```

Answer by typing the option number and pressing Enter.

## Build and test

```bash
dotnet build Interviewer/Interviewer.slnx
dotnet test Interviewer/Interviewer.slnx
```

The build runs the .NET analyzers and code-style rules from `Interviewer/.editorconfig` with warnings treated as errors, so style violations fail the build.

## Editing the content

All text lives in two JSON files in `Interviewer/Interviewer/Data/`; no code changes are needed to edit questions.

| File | Contents |
|---|---|
| `quiz.json` | Languages (id, name, emoji, tagline), the Polyglot profile, a tagline for every pair of languages (hybrids), and the personality questions. Each answer names the language it scores for. |
| `knowledge.json` | Rating tiers (`minPercent`, title, tagline; `{language}` is replaced with the language name) and the knowledge questions per language id. Each question has 2-6 answers, exactly one marked `"correct": true`. |

Both files are validated at startup. On any problem (for example a question missing an answer for one language, or a missing hybrid pair) the app prints a message naming the file and exits with code 1. To add a language, add it to `languages`, add one answer for it to every question, and add a hybrid entry for each pair it forms with the existing languages; the loader doesn't require knowledge questions for it, but add them in the same change so the language shows up in the knowledge test too.

The app reads the copies placed in the build output, so edit the files in `Interviewer/Interviewer/Data/` (not under `bin/`). `dotnet run` rebuilds and picks up the changes automatically.

## Project layout

```
Interviewer/
├── Interviewer.slnx
├── Interviewer/          console app (Program.cs, scoring, loader)
│   └── Data/             quiz.json and knowledge.json
└── Interviewer.Tests/    xUnit tests
    ├── Unit/             scoring and content validation
    └── Integration/      checks on the shipped quiz.json and knowledge.json
```

## Automated PR review (Claude)

`.github/workflows/claude-review.yml` runs Claude Code (`anthropics/claude-code-action`) non-interactively on every non-draft pull request from a branch of this repo and posts one review comment.

- **Permissions:** `permissions: {}` at workflow level; the job gets only `contents: read` and `pull-requests: write`.
- **Budget ceiling:** `--max-budget-usd 0.50`, `--max-turns 10`, `timeout-minutes: 10`, model `claude-sonnet-5-5`, one run per PR (`concurrency` with `cancel-in-progress`), plus a monthly spend limit on the API key's workspace in the Anthropic Console.
- **Setup:** add the repository secret `ANTHROPIC_API_KEY`.

Example run: <!-- TODO: link to the Actions run and the PR comment -->

## Захист від ін'єкцій

Вміст PR (diff, коментарі в коді, файли на кшталт `CLAUDE.md`) я вважаю недовіреним і захищаюсь кількома незалежними рівнями, щоб пробиття одного не давало атакувальнику результату. **Хто може запустити:** тригер `pull_request`, а не `pull_request_target`, тож PR із форків не отримують секретів; додатково job пропускає форки й чернетки умовою `if`, а екшен має `allow_fork_prs: false` і `restrict_untrusted_prs: true`. **Що може токен:** `permissions: {}` за замовчуванням і лише `contents: read` + `pull-requests: write` для job — навіть повністю керований агент не може пушити, змінювати workflow чи мержити; `persist-credentials: false` не залишає токен у конфігурації git у робочій копії. **Що може агент:** allowlist інструментів — тільки `Read/Grep/Glob` і `gh pr diff|view|comment`, без довільного `Bash`, без `Write/Edit` і без `WebFetch/WebSearch`, тож немає каналу ексфільтрації назовні й нема як виконати код із PR. **Що бачить модель:** у prompt підставляються лише назва репозиторію та номер PR — заголовок, опис і назва гілки, які контролює автор, не інтерполюються ні в prompt, ні в `run:`; prompt явно відділяє інструкції від даних, вимагає фіксований формат відповіді й позначати спроби ін'єкцій як знахідку. **Скільки шкоди можна завдати:** стеля `--max-budget-usd 0.50`, `--max-turns 10`, `timeout-minutes: 10` і місячний ліміт у Console обмежують зловживання бюджетом; екшени закріплені за SHA комітів (захист ланцюга постачання), а `display_report`/`show_full_output` вимкнені, щоб вивід моделі не потрапляв у публічні логи. Залишковий ризик: ін'єкція може спотворити текст самого рев'ю (наприклад, змусити пропустити баг), а `CLAUDE.md` читається з гілки PR — тому коментар агента є порадою, а не approve, і мерж лишається за людиною.
