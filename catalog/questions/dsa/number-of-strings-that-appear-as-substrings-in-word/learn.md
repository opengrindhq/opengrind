## Pattern

Check each small item against one big container, and total the yes answers.

## Key insight

A pattern counts when it sits anywhere inside the word, not only at the start. Each entry in the list is its own question, so repeats are asked and counted again.

## Questions that lead there

1. For one pattern, what would prove it counts?
2. Where in the word could that pattern start?
3. If two entries are the same string, does the second one still count?
4. What do you add up at the end, and for which entries?

## Traps

- **Checking only the start of the word.** Ask where the pattern can start. Let them run `middle-run-trap`.
- **Removing repeated entries.** Ask whether the statement says each entry counts. Let them run `repeated-entries`.
- **A pattern longer than the word.** Ask what should happen when no slice can hold it. Let them run `longer-pattern`.

## Prerequisites

- Strings and slicing.
- Loops over a list with a running total.
