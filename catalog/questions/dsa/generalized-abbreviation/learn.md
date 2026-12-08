## Pattern

Decide each position in turn, with one rule about what may come right before a choice.

## Key insight

Every answer is a split of the word into kept letters and replaced runs. Forbidding two replaced runs in a row makes each answer come from exactly one sequence of choices.

## Questions that lead there

1. For a two-letter word, how many choices does each letter have?
2. If the first letter becomes a number, what may the second position be?
3. What would two numbers sitting next to each other read as?
4. When a run is replaced, where does the next decision start?
5. How many answers does a word of n letters have, if you count the choices?

## Traps

- **Only one run.** Ask: "Can two separate letters both be replaced in one form?" Let them run `cloud`.
- **Touching runs.** Ask: "What does 11 read as in the answer?" Let them run `two-letters-st`.

## Prerequisites

- Recursion over the positions of a string.
- Undoing a choice after trying it, so the next choice starts clean.
