## Pattern

Checking a set of edits against one fixed string, then writing the result in a single walk along it.

## Key insight

Every edit is checked against the original string, so the edits do not interfere with each other. Keep the edits that really match, then build the answer by copying the untouched text and inserting each target where its match was.

## Questions that lead there

1. If one edit makes the string longer, where does the text after it sit now?
2. Does the statement have you apply the edits one after another, or check them all against the same string?
3. How can you tell whether a source sits at one index of the original string?
4. Once you know the matches, in what order do the pieces go into the answer?
5. What does each check cost, and how many checks are there?

## Traps

- **Applying the edits in turn.** Ask: "An earlier edit changed the length of the text. Where is a later edit's source now?" Let them run `sequential-trap`.
- **Reading past the end.** Ask: "The source is longer than what is left of the string. Does your check cope?" Let them run `source-past-end`.
- **Skipping the check.** Ask: "What should happen when the source is not at that index?" Let them run `unchecked-trap`.

## Prerequisites

- String slicing and comparison.
- Keeping pieces in order and joining them.
