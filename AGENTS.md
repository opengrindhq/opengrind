# Rules for anyone changing this repo (people and coding agents)

Read this first. `CLAUDE.md` and `.gemini/settings.json` point here; there is no other copy.

## What you're changing → what to read → what to run

| You're changing | Read first | Run before you push |
|---|---|---|
| a question, list or company | `docs/catalog-format.md` | `jobs/local/local.sh check <ids>` |
| a system design (HLD), LLD, ML, GenAI or AI infrastructure question, or any explanation or lesson | `docs/writing-stories.md`, then its kind's page | `jobs/local/local.sh check <ids>` |
| an SQL question's pictures, editorial or lessons | `docs/writing-sql.md` | `jobs/local/local.sh check <ids>` |
| a coding (DSA) question's explanation, pictures or lesson | `docs/writing-coding.md` | `jobs/local/local.sh check <ids>` |
| a chapter not yet rewritten as a story, or an app task | `docs/writing-solutions.md` | `jobs/local/local.sh check <ids>` |
| either app | `docs/two-apps.md`, `docs/mac/` | `jobs/local/local.sh check` |
| a file format or the API | `formats/` first, then both apps | `jobs/local/local.sh check` |
| `shared/` (themes, prompts, web pages, recorded cases, the tour) | `docs/two-apps.md` | `jobs/local/local.sh sync`, then `check` |
| how data moves, or anything a README diagram shows | `docs/diagrams/specs/` | `jobs/local/local.sh diagrams`, then `check` |
| a release, a publish or the API's deploy | `docs/releasing.md` | only when a maintainer asked for it |

New here? `jobs/local/local.sh setup` once. It also installs a pre-push hook that runs the fast checks.

## Never

- Commit a key or token.
- Name or link another website, or say where evidence comes from: not in the app, the catalog, docs, code comments, commit messages, issues or test notes.
- Type an expected test output by hand or have a model write it. Outputs come from running the solutions.
- Change one app only. If a change truly can't apply to the other, end the commit with `Parity: mac only, <why>` (or `windows only`).
- Deploy, publish or release unless your maintainer asked for it now.
- Spend a paid AI key on tests. Use the fakes, the recorded cases and free throwaway Workers.
- Show made-up numbers, posts or companies in the app. `mac/tools/sample-evidence` makes sample files for looking at screens, only ever with sample data.

## Done means

The checks pass, both apps changed, docs and diagrams updated in the same change, and the pull request says why.

## Documentation

Docs say how to use and change the repo. They don't record what changed or why: that's git history and the pull request.

- `README.md`: short. What OpenGrind is, its diagrams, what's where, how to run it.
- `docs/catalog-format.md`: what is stored for each question and why.
- `docs/writing-stories.md`: how to write a design question as a story, every file in order, and how every explanation of any kind reads. `docs/writing-hld.md`, `docs/writing-lld.md`, `docs/writing-ml.md`, `docs/writing-genai.md` and `docs/writing-aiinfra.md` add what each kind needs. Keep them short and current: add what reviews catch, and take out what they no longer do.
- `docs/writing-sql.md`: how to write an SQL question's pictures (drawn from real rows), editorial and lessons.
- `docs/figures.md`: how to write `figures.yaml`.
- `docs/writing-coding.md`: how to write a coding question's explanation on pictures that step through a real run, and where each question stands.
- `docs/writing-solutions.md`: the older chapter format, for fixes to questions not yet rewritten as stories, and app tasks.
- `docs/two-apps.md`: how to change the Mac and Windows apps together, step by step. Keep it current when a step changes.
- `docs/releasing.md`: how a maintainer releases the apps, publishes and deploys the API.
- `docs/mac/`: the Mac app's architecture, modules, testing, tools and UI.
- `docs/diagrams/`: the README's pictures and buttons as code. Edit a spec, run `jobs/local/local.sh diagrams`, commit the spec and both SVGs. `check` fails when an SVG is out of date.

Rules:
- **No other Markdown files** anywhere, except question content in `catalog/questions/` (`statement.md`, `learn.md`, `solutions/editorial.md`, and a design question's `solution.md`, with the story checks' test question's own), an app's README in each framework (`catalog/apps/<app>/<framework>/README.md`, its API contract), the Mac app's prompt templates (`mac/Sources/OpenGrindCore/Resources/Prompts/`), which are data, and GitHub's own files in `.github/`. `jobs/check-docs` enforces this.
- **Docs never restate code.** No API listings, no field-by-field copies of what a schema already says, no step-by-step of what a function does.
- **Update the docs in the same change** as the code they describe.
- Write plainly, in short sentences, from the reader's side.

## The design we follow

`formats/` fixes the file formats the app, its data and its updates use. Build against them, and change a format there first.

## Two apps

The Windows app (`windows/`, C#) is the Mac app's twin. Follow `docs/two-apps.md`.

- Every Swift file has a C# twin at the same path with the same names: `mac/Sources/OpenGrindCore/Engine/InterviewEngine+Board.swift` and `windows/OpenGrind.Core/Engine/InterviewEngine+Board.cs`. A change to one is made to the other in the same change.
- What isn't app code (themes, prompts, web pages, recorded cases, the tour) lives once, in `shared/` and `formats/`. Change it there, then run `jobs/local/local.sh sync` for the Mac's copies. Each app's system glue (speech, sandbox, keys, installer) has no twin.
- The Mac app is the reference for logic. `shared/fixtures` is recorded by running its code, never written by hand.
- `jobs/local/local.sh check` fails on a change that reaches one app only.

## Content

- A well-known problem keeps the name people know it by; one few people know by name gets a plain title of our own. Everything else (statement, examples, tests, solutions, notes) is written fresh, never copied.
- Run `jobs/local/local.sh check <ids>` before pushing a change to `catalog/`. It runs every check that applies to each question: its category's verify, the plain task and technique, and for DSA and SQL the repeat check, which runs the new question against the others' tests. Run the full `jobs/local/local.sh check` after new questions merge.
- To write a system design, LLD or ML question, follow `docs/writing-stories.md` and its kind's page. Any other explanation or lesson follows the same page's "Words".

## Testing

- Test only what your change might break. A full pass of everything takes about an hour; run it only when asked.
- Lessons and interviews are checked by simulated sessions that agents read, not by hand (`docs/mac/testing.md`).

## How changes land

- Maintainers push and merge without waiting for a review.
- A pull request from anyone else lands when a maintainer has read it, seen the checks pass and merged it.
- The jobs machine's GitHub App may merge its own content pull request without a maintainer, only when all of these hold: it changes nothing but questions' own folders under `catalog/`, `jobs/local/local.sh check <ids>` passes for every question in it, the review gates pass, and it was made in a writer run a maintainer started.
- A question-writing contributor's pull request (a listed login, a `story-*` branch, only folders under `catalog/questions/`) merges itself when CI is green (`.github/workflows/merge-writer-prs.yml`). A failed repeat check holds it. A run whose only failure is the `checks` job is re-run once. The merge closes the writer's "Write <id>" issue.
- Nobody force-pushes or deletes `main`.

## Costs and secrets

- Keep it free to run: reads are static files, the server only takes writes.
- CI (`.github/workflows/ci.yml`) runs on every pull request and push to `main`: `jobs/local/local.sh check`, then `check <ids>` for each changed question, scoped to what changed (`jobs/local/ci_plan.py`). The Swift and .NET suites run only when app code, `shared/`, `formats/` or a Codebase question changed, and the whole catalog's build (`local.sh catalog`) only when what every page is made from changed; everything runs weekly. Run the same checks before you push; nothing deploys by itself.
- Keys never live in the repo. Maintainers get them from the maintainers' key kit; `docs/releasing.md` says which command needs which.
