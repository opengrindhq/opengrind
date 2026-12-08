## Pattern

A window over a list that grows at one end and shrinks at the other, keeping the shortest window that meets a condition.

## Key insight

Every number is positive, so the sum only rises as the window grows and only falls as it shrinks. Once a window reaches the target, the left end can move forward until the window stops reaching it. The right end never has to move back, so each number enters and leaves the window at most once.

## Questions that lead there

1. If every number is positive, what happens to the sum when the right end moves forward?
2. Why is it safe to move the left end once the sum reaches the target?
3. After a big number arrives, how many numbers may have to leave from the left?
4. What should the answer be when no run reaches the target?
5. Why does starting over from every number cost so much more?

## Traps

- **Shrinking only once.** Ask how many numbers can leave the window after one big number arrives. Let them run `one-shrink-trap`.
- **Returning the window length when nothing fits.** Ask what the answer is when no run reaches the target. Let them run `no-subarray-long-enough`.
- **Starting over at every number.** Ask how many additions that repeats on the largest input. Let them run `all-ones-no-answer`.

## Prerequisites

- Arrays and index arithmetic.
- Running totals.
- Reasoning about when a window is minimal.
