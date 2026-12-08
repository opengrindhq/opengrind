## Pattern

A single pass that fixes each pair locally, so the whole list ends up in the required pattern.

## Key insight

Swapping the two values at one position only affects the pair before it and the pair after it. The swap always moves a value that helps the pair before it. So you can fix each pair as you reach it, and never have to come back.

## Questions that lead there

1. Write the sort-first answer out loud. What does sorting do that the statement does not ask for?
2. Look at position 0. What does it need from the next value?
3. Look at position 1. Does it need the same kind of comparison as position 0?
4. If a pair is wrong, which other pairs can a swap change?
5. Does a swap ever make the pair before it wrong?

## Traps

- **Checking only the even positions.** Ask what the odd positions need. Let them run `rising-three`.
- **Returning the list sorted.** Ask whether sorted order zigzags. Let them run `increasing`.

## Prerequisites

- Lists and indexes, including comparing neighbours.
- Saying why a local fix is safe, at least informally.
