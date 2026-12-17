# Contributing to OpenGrind

Thank you for helping. The rules for changing this repo, for people and coding agents alike, are in [AGENTS.md](../AGENTS.md). Read it first: this page only gets you started.

## Set up

From the repo's root, on a Mac or Linux:

```sh
jobs/local/local.sh setup
(cd mac/board && npm ci)
```

It makes `.venv` with what the checks need, and installs a pre-push hook that runs the fast checks before every push. You need Python 3, Node 22 or later and git. Changing an app also needs Xcode's command line tools (Mac) or .NET (Windows). Writing a coding question also needs Java 21 and a C++ compiler with libc++ (on Ubuntu, `libc++-18-dev libc++abi-18-dev`), to run every solution.

## Write a question

There are thousands of questions whose explanations are still to be written or rewritten, and this is the most useful help there is.

1. **Pick one.** `jobs/local/local.sh todo <kind> --claims` lists a kind's questions still to write, most-asked first, with where each one stands. Kinds: `dsa`, `sql`, `hld`, `lld`, `ml`, `genai`, `aiinfra`. Pick one nobody has claimed.
2. **Claim it.** Open a "Write a question" issue with its id. A claim lasts 14 days; open a draft pull request within them, even unfinished, or the question goes back to the list.
3. **Write it** from its kind's guide, starting at "Where is your question now?":
   - coding (DSA): [docs/writing-coding.md](../docs/writing-coding.md)
   - SQL: [docs/writing-sql.md](../docs/writing-sql.md)
   - system design, LLD, ML, GenAI and AI infrastructure: [docs/writing-stories.md](../docs/writing-stories.md), then the page for [HLD](../docs/writing-hld.md), [LLD](../docs/writing-lld.md), [ML](../docs/writing-ml.md), [GenAI](../docs/writing-genai.md) or [AI infrastructure](../docs/writing-aiinfra.md)

   Each guide's "Writing it with agents" says how to write one with a coding agent, stage by stage. For coding and SQL
   questions, `jobs/local/local.sh write <dsa|sql> <id>` runs those stages for you on your Claude plan (Claude Code
   signed in, and Playwright for the sheets: `npm ci` and `npx playwright install chromium` in `mac/board`).
4. **Check it.** `jobs/local/local.sh check <id>` passes. For a coding or SQL question, look at every step's sheet too.
5. **Open a pull request** with the question's folder and nothing else, and link your issue. A maintainer reads it, looks at its pictures, and merges it. A question you write is yours to finish: if a reader finds something, the fix comes to your pull request.

## Before you open a pull request

- Run `jobs/local/local.sh check`, and it passes (for a question, `jobs/local/local.sh check <id>`).
- A change to one app is made to the other in the same pull request (see [docs/two-apps.md](../docs/two-apps.md)), or the commit says why not with a `Parity:` line.
- The docs that describe what you changed are updated in the same pull request.
- Fill in the pull request template.

## How a pull request lands

A maintainer reads it and merges it. There is no other review step.

## Security

Don't open an issue for a security problem. See [SECURITY.md](SECURITY.md).
