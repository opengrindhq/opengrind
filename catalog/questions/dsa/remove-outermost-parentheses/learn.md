## Pattern

A running count over one pass. The count decides what to do with each character.

## Key insight

A bracket is on the edge of a block exactly when no other pair is open around it. One number, up on `(` and down on `)`, says how many are. Check it before going up and after going down, so a bracket's own pair never counts.

## Questions that lead there

1. Show `question`. Which brackets does each block lose?
2. Point at the third bracket. Which pairs are open around it? And around the first one?
3. So what is true of a `(` that starts a block? What about a `)` that ends one?
4. How would you find that out for one bracket, with no cleverness? Show `recount`, then step through it.
5. What does the shaded triangle cost for 100,000 brackets?
6. Move on by one bracket. How much can the count change?
7. So what one number do you carry along? Show `depth`, and step to the first bracket that is kept.
8. At a `(`, do you check before or after adding one? Why?
9. At a `)`, the order flips. What goes wrong if it doesn't? Step on to the end of the first block.
10. What does the last block add to the answer?

## Traps

- **Cutting the ends off the whole string.** Ask how many blocks the string has. Let them run `pair-then-nest`.
- **Stopping after the first block.** Ask what the count does when the next block starts. Let them run `nest-then-pair`.
- **Checking a closing bracket before taking one away.** Ask whether its own pair is around it. Let them run `bare-pair`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a running count that goes up and down.
