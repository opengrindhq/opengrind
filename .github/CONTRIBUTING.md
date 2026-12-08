# Contributing to OpenGrind

Thank you for helping. The rules for changing this repo, for people and coding agents alike, are in [AGENTS.md](../AGENTS.md). Read it first: this page only gets you started.

## Set up

On a Mac, from the repo's root:

```sh
jobs/local/local.sh setup
```

It makes `.venv` with what the checks need, and installs a pre-push hook that runs the fast checks before every push. You need Python 3, Node 22 or later, and Xcode's command line tools.

## Before you open a pull request

- Run `jobs/local/local.sh check`, and it passes.
- A change to one app is made to the other in the same pull request (see [docs/two-apps.md](../docs/two-apps.md)), or the commit says why not with a `Parity:` line.
- The docs that describe what you changed are updated in the same pull request.
- Fill in the pull request template.

## How a pull request lands

A maintainer reads it and merges it. There is no other review step.

## Security

Don't open an issue for a security problem. See [SECURITY.md](SECURITY.md).
