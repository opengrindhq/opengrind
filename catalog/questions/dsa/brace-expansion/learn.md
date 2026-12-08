## Pattern

Expand a pattern of positions, each with a set of choices, into every combination of choices.

## Key insight

Each position multiplies the words built so far by its number of choices. Plain letters multiply by one. Growing the list position by position builds every combination once, and nothing else.

## Questions that lead there

1. If a position has three options, how many words does it turn one word into?
2. A plain letter has only one option. What does it do to the number of words?
3. If you build the words in the order the string is read, are they in the order the question wants?
4. What happens to a letter at the very end of the string?
5. How would you check the number of words before you build them?

## Traps

- **Not sorting.** Ask what order the options come out in, and whether the question asks for it. Let them run `unsorted-options`.
- **Groups out of order.** Ask whether the words built from two groups are sorted just because each group is. Let them run `unsorted-two-groups`.
- **The tail.** Ask what happens to letters after the last brace. Let them run `trailing-letter`.

## Prerequisites

- Strings and indexing. Finding the closing brace after an opening one.
- Building every combination of choices, one position at a time.
