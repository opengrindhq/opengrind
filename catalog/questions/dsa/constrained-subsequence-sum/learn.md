## Pattern

Build the best answer for each position from the best answers just before it, and keep the best of a sliding window at hand.

## Key insight

The best subsequence ending at a position is its own value plus the best carry from earlier, where a negative carry is never taken. And a position with a smaller best sum than a newer one can never be the carry again, so only a decreasing run of positions has to be kept.

## Questions that lead there

1. Write `best[i]` in words. What are the two ways a subsequence can end at position `i`?
2. In your recurrence, what happens when every earlier best sum is negative?
3. Which earlier positions can `i` continue from?
4. As `i` moves forward, which earlier positions fall out of reach?
5. If two positions both can carry into `i`, and one has the larger sum, is the other ever needed again?
6. What order must the positions sit in, so that the front is always the one to carry?

## Traps

- **Carrying a negative sum.** Ask: "What if every sum in reach is negative?" Let them run `negative-prefix`.
- **Only the neighbour.** Ask: "Must the next pick be the very next position?" Let them run `adjacent-trap`.

## Prerequisites

- Dynamic programming over a single array.
- A deque, and what it means to pop from the front and the back.
