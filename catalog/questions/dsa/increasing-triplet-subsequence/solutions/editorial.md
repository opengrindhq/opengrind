## Try every triple

Check every set of three positions, in order, and see whether their values rise. This is correct and easy to write, but a list of 500,000 values has about 2 × 10^16 such sets. It's O(n³) time and O(1) space.

## Scan each middle value

Every rising triple has a middle value. For each position, scan the values before it for a smaller one, and the values after it for a larger one. The check is correct, but each position costs a full scan, so the total is O(n²) time and O(1) space.

## Smallest before, largest after

Precompute two arrays in linear time: the smallest value before each position, and the largest value after it. A position is the middle of a triple exactly when its value sits strictly between those two. One pass builds the arrays and one checks them: O(n) time, O(n) space.

## Two markers, one pass

Keep `first`, the smallest value seen so far, and `second`, the smallest value that already has something smaller before it. A value that is larger than `second` must come after both markers, so it completes a rising triple. Any other value lowers one of the markers and the scan goes on. O(n) time, O(1) space.

Walk through `[6, 1, 8, 3, 9]`:

| Value | first | second | What happens |
|---|---|---|---|
| 6 | 6 | infinity | first becomes 6 |
| 1 | 1 | infinity | 1 is not above first, so first becomes 1 |
| 8 | 1 | 8 | 8 is above first, so second becomes 8 |
| 3 | 1 | 3 | 3 is above first but not above second, so second becomes 3 |
| 9 | 1 | 3 | 9 is above second, so the answer is true |

The rising triple is 1, 3, 9.
