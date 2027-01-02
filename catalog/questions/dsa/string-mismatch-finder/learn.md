## Pattern

A linear scan over two strings at once, keeping each index where they differ.

## Key insight

The strings have the same length, so index `i` in one has exactly one partner, index `i` in the other. Those two characters alone decide whether the index belongs in the answer.

## Questions that lead there

1. Show `question`. At which indices do the two strings differ? How did you find them?
2. Both strings have a t. Why don't they match at index 4?
3. Pick one index. What do you need to read to decide whether it belongs in the answer?
4. Does any other index change that decision?
5. So what does your loop do at each index? Show `walk`, then step through it.
6. Why doesn't the walk stop at the first orange index?
7. Do we need to sort the list at the end?
8. What if the strings are identical? Show `no-difference`, then step through it. When can we be sure that nothing differs?
9. What if we made both strings lowercase first? Show `ignore-case`, then step through it.
10. Could any solution skip an index? What does the walk cost?

## Traps

- **Making both strings lowercase first.** Ask: "Are a and A the same character?" Let them run `case-trap`.
- **Returning an empty list when nothing differs.** Ask what the question wants for identical strings. Let them run `example-3`.
- **Stopping at the first difference.** Ask whether a later index can differ too. Let them run `example-1`.
- **Asking only whether a character appears in the other string.** It may sit at another index. Let them run `swapped`.
- **Counting from 1.** The first index is 0. Let them run `single-diff`.
- **Removing spaces first.** The characters after a space move to other indices. Let them run `dash-spaces`.

## Prerequisites

- Reading the character at an index of a string.
- Adding to the end of a list inside a loop.
