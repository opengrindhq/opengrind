## Pattern

A window of fixed length that slides along the text, with its contents kept up to date as it moves.

## Key insight

Two windows that are one step apart differ by exactly two letters: one leaves and one enters. If you keep the letter counts, you can update them in constant time and never rebuild the window.

## Questions that lead there

1. How many stretches does `s` have, and how long is each one?
2. For one stretch, how do you know it is an anagram of `p`? Does the order of its letters matter?
3. When the stretch moves one place, which letters change?
4. What do you have to store so that the update takes constant work?
5. Does the first stretch need a special start, or can every step use the same update?

## Traps

- **Matching only the set of letters.** Ask whether the counts must match too. Let them run `trap-same-set`.
- **Missing the last start.** Ask what the largest valid starting index is. Let them run `trap-last-start`.
- **Rebuilding each window.** Ask how much of the window changes in one step. Let them run `large-repeat`, which is too slow with a full rebuild.

## Prerequisites

- Counting with an array or a map.
- Fixed-size windows over a string.
- Thinking about how a value changes when the window moves.
