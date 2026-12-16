<div align="center">

<img src="mac/scripts/app/icon/icon-256.png" width="112" alt="">

# OpenGrind

Practise interview questions, and see how recently and how often companies ask them.<br>
A free, open-source desktop app for Mac and Windows. No account needed.

<p>
<a href="https://github.com/opengrindhq/opengrind/releases/latest"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/diagrams/button-mac.dark.svg"><img alt="Download for Mac" src="docs/diagrams/button-mac.light.svg" height="52"></picture></a>
<a href="https://apps.microsoft.com/detail/9NDD8WQ3MJ3K"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/diagrams/button-windows.dark.svg"><img alt="Get it for Windows" src="docs/diagrams/button-windows.light.svg" height="52"></picture></a>
<a href=".github/CONTRIBUTING.md"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/diagrams/button-contributing.dark.svg"><img alt="Contributing" src="docs/diagrams/button-contributing.light.svg" height="52"></picture></a>
</p>

</div>

## What you can do

- **Explore** thousands of coding, SQL, system design, low-level design, codebase, behavioural and fundamentals questions, and see which companies asked each one, and when.
- **Plan** with short lists to start from, a goal for the company you are interviewing at, and lists of your own.
- **Practise** in an editor that runs your code on your own computer, hidden tests included, in Python, Java, C++ or JavaScript, with hints and written solutions.
- **Learn** with a teacher that talks you through a solution and draws it on a board.
- **Interview** with a mock interviewer that listens, talks back, and writes you a report.

## How it works

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/diagrams/how-it-works.dark.svg">
  <img alt="How OpenGrind works: the catalog in this repo goes through the Publisher to signed files; the app reads the files, and sends only writes to the API." src="docs/diagrams/how-it-works.light.svg">
</picture>

- **Questions live in this repo** as plain files in `catalog/`. Every solution runs on every test before anything ships, and expected outputs come from running them.
- **The Publisher** turns the catalog and the company facts from the maintainers into small signed files on Cloudflare. Reading them is free, so OpenGrind costs nothing to run however many people use it.
- **The app keeps you on your computer.** Pages open from a local database, your code runs locally, and so does speech. Only AI calls leave: to your own key, a local model, or the optional OpenGrind plan.
- **The API only takes writes:** sign-in, interviews people share, "I was asked this too", and flags.

## Inside the app

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/diagrams/inside-the-app.dark.svg">
  <img alt="Inside the app: screens on top of an engine, a local database, a code runner, speech and AI clients." src="docs/diagrams/inside-the-app.light.svg">
</picture>

The Mac app (Swift) and the Windows app (C#) are twins: the same parts, the same file names and the same recorded test cases. [docs/two-apps.md](docs/two-apps.md) says how to change both.

## What's where

```
catalog/    the questions (one folder each), companies, lists, topics, and the apps codebase tasks run on
formats/    the file formats and API contract that everything builds against
jobs/       the checks, the catalog build, the Publisher, and local.sh, which runs them
server/     the API: a Cloudflare Worker and its database migrations
mac/        the Mac app (Swift)
windows/    the Windows app (C#, WinUI 3)
shared/     what both apps read: themes, prompts, web pages, recorded test cases, the tour
docs/       how-to guides, and the diagrams on this page
```

## Run it

### The checks

Needs Python 3.14, clang++, a JDK and Node.

```bash
jobs/local/local.sh setup      # the local environment and the pre-push hook, once
jobs/local/local.sh check      # the questions you changed, both apps, the docs and the diagrams
```

### The Mac app

Needs an Apple-silicon Mac on macOS 26 with the Xcode command-line tools.

```bash
mac/scripts/build-app.sh && open mac/build/OpenGrind.app
```

### The Windows app

Needs Windows 11 with the .NET 10 SDK. The logic also builds and tests on a Mac.

```bash
cd windows
dotnet test --solution OpenGrind.slnx
dotnet build OpenGrind.App/OpenGrind.App.csproj
```

## Contributing

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/diagrams/from-a-change-to-your-computer.dark.svg">
  <img alt="From a change to people's computers: run the checks, open a pull request, a maintainer merges it, then the Publisher or a release ships it." src="docs/diagrams/from-a-change-to-your-computer.light.svg">
</picture>

Start with [AGENTS.md](AGENTS.md). It's for people and coding agents alike, and says what to read and run for each kind of change:

- Write a question's explanation: pick one with `jobs/local/local.sh todo <kind>`, claim it, and follow [CONTRIBUTING](.github/CONTRIBUTING.md), "Write a question"
- Add or fix a question: [docs/catalog-format.md](docs/catalog-format.md)
- Write a design question, start to finish: [docs/writing-stories.md](docs/writing-stories.md), then the page for [system design](docs/writing-hld.md), [low-level design](docs/writing-lld.md), [ML](docs/writing-ml.md), [GenAI](docs/writing-genai.md) or [AI infrastructure](docs/writing-aiinfra.md)
- Write a coding question: [docs/writing-coding.md](docs/writing-coding.md)
- Write an SQL question: [docs/writing-sql.md](docs/writing-sql.md)
- Change the apps: [docs/two-apps.md](docs/two-apps.md) and [docs/mac/](docs/mac/)
- Change a diagram or a button on this page: edit its spec in [docs/diagrams/specs/](docs/diagrams/specs/), then `jobs/local/local.sh diagrams`

## License

GPL-3.0 for the apps and jobs, AGPL-3.0 for the API ([server/LICENSE](server/LICENSE)), CC BY-SA 4.0 for the catalog ([catalog/LICENSE](catalog/LICENSE)).
