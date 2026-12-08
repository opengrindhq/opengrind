## Pattern

Read the path as a list of parts, and keep the names that survive on a stack. A double dot is an undo of the last name kept.

## Key insight

A double dot always undoes the most recent name that was kept. The most recent name is the top of a stack, so each part is handled with one push or pop.

## Questions that lead there

1. Which parts of the path leave the answer unchanged?
2. What does a double dot undo?
3. Which of the names you have kept so far is the one it undoes?
4. What should a double dot do at the root?
5. How do you turn the names you kept back into a path?

## Traps

- **Three dots.** Ask whether three dots are the same part as two. Let them run `triple-dot`.
- **Going above the root.** Ask what a double dot at the root should do. Let them run `root-climb`.
- **Repeated slashes.** Ask what an empty part between two slashes means. Let them run `double-slash`.

## Prerequisites

- Splitting a string on a character.
- Using a stack to undo the most recent step.
