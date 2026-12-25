## Pattern

A fixed-size block sliding along a list, replaced by one number: the run of values, up to this one, that each go up by exactly one.

## Key insight

A block of `k` values is good exactly when the run at its last value is at least `k`. The next value adds one new pair, so the run is updated with one comparison.

## Questions that lead there

1. Show `question`. What does the first block score? What about the next one, and why?
2. When a block is good, where is its largest value?
3. How would you score every block with no cleverness at all? Show `every-block`, then step through it.
4. Look at the crosses in the grid. Which pair was compared twice?
5. Two blocks that start side by side share most of their pairs. Which pair is new?
6. You stand on a value and know how many values in a row, up to here, went up by exactly one. What can you say about the block that ends here?
7. What happens to that number when the next value is one more? And when it isn't? Show `one-walk`, then step through it.
8. The run is 2 and the block is 3. How do you know the block holds a bad step?
9. What if the values keep climbing after a block is full? Show `longer-run`, then step through it. Why "at least `k`" and not "exactly `k`"?
10. What if two neighbours are equal? Show `equal-values`, then step through it.
11. What does the walk do when `k` is 1?

## Traps

- **Letting equal neighbours through.** Ask what the step between two equal values is. Let them run `equal-steps-trap`.
- **Accepting any climb.** Ask whether going from 3 to 5 is a step of one. Let them run `ascending-gap-trap`.
- **Checking only the ends of a block.** Ask what the middle value is doing. Let them run `ends-only-trap`.
- **Scoring only when the run is exactly k.** A longer run ends a good block at every new value. Let them run `example-4`.
- **Starting the run again at 0.** The new value is itself a run of one. Let them run `example-1`.

## Prerequisites

- Reading a list with an index and comparing neighbours.
- Keeping a count that is updated at each step of a loop.
