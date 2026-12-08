## Pattern

A plain scan from one end of the list, stopping at the first hit.

## Key insight

The list is unsorted, so nothing lets you skip positions. Walking in order and stopping at the first match finds the first occurrence. The answer -1 is only known after the last position has been checked.

## Questions that lead there

1. If you had to find one card in an unsorted pile, what would you do?
2. Which position do you check first?
3. When can you stop before reaching the end?
4. If the target appears twice, which position do you report, and when do you first see it?
5. What do you return if you reach the end without a match?

## Traps

- **Returning the last match.** Ask which occurrence the statement wants. Let them run `repeat-trap`.
- **Returning the length when nothing matches.** Ask what -1 is meant to say. Let them run `missing-trap`.
- **Empty lists.** With no positions there is nothing to check. Let them run `empty-list`.

## Prerequisites

- Lists and indexing from 0.
- Loops with an early return.
