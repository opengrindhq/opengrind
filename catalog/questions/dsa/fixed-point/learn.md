## Pattern

A sorted list where a question about one position can rule out a whole block of positions at once.

## Key insight

Since the values are distinct and sorted, value minus position never gets smaller as you move right. So once a position's value is at least its position, every position after it is too. Only the first such position can be the smallest match, and only it needs checking.

## Questions that lead there

1. Check the middle position. Is its value below its position, at it, or above it?
2. Suppose the middle value is above its position. What happens to values further right?
3. Suppose the middle value is below its position. What happens to values further left?
4. Do matches have to be spread out, or can they come in a run?
5. If the middle position matches, can a smaller position match too?
6. Once you can throw away half the positions each step, what is left to check?

## Traps

- **Stopping at the first match you see.** Ask whether a match in the middle can have a smaller match to its left. Let them run `fixed-run`.
- **Trusting the first position that is ahead of its value.** Ask what that position's value actually is. Let them run `all-ahead`.
- **Searching a list where a match sits on the left half.** Ask what the search should do when the middle is a match. Let them run `fixed-after-negative`.

## Prerequisites

- Searching a sorted list by halving the range.
- Reasoning about what changes between neighbouring values.
