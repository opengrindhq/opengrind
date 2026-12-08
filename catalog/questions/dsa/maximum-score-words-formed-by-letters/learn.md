## Pattern

Choosing a set of items under a shared limit, where each item is either taken or left, and the limit is a supply of letters.

## Key insight

Each word is a take-or-skip decision. Taking a word uses up letters, so a choice that runs out of a letter can be dropped at once. A word that does not fit is skipped, not a reason to stop: later words may still fit.

## Questions that lead there

1. Each word is either written or not. How many collections are there for 14 words?
2. For one collection, how do you check that the supply covers it?
3. What changes when you take a word, and how do you undo it?
4. If a word does not fit, what does that tell you about every collection that starts with it?
5. Is the best collection always the one that uses the most words?

## Traps

- **Picking the best word first.** Ask: "What does the top word leave for the others?" Let them run `greedy-trap`.
- **Counting each letter once.** Ask how many copies a word with a repeated letter needs. Let them run `repeat-letters`.
- **Stopping at the first word that does not fit.** Ask whether a later word could still fit. Let them run `partial-letters`.
- **Writing a word twice.** Ask whether spare letters let a word be used again. Let them run `word-once`.

## Prerequisites

- Recursion over a list, with one decision per element.
- Counting letters with a table of 26 entries.
- Undoing a change when returning from a recursive call.
