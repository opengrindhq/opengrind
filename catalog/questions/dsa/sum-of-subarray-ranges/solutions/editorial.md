## Rebuild each piece and measure it

For every start and every end, take the piece, find its largest and smallest values, and add their difference to a running total. This is correct and easy to check by hand. It does about n³/6 comparisons, which is roughly 1.7 × 10⁸ at n = 1000, so it is too slow in Python.

## Grow each piece and keep its extremes

Fix the start, then move the end one place right at a time. Keep the running largest and smallest values of the piece, update them with the new value, and add the gap. That is one pass per start: O(n²) time and O(1) space.

At n = 1000 that is about 5 × 10⁵ steps, so this approach is fast enough at the limits. It is not the best, but the limit makes it a sound choice.

## Sum the largest and smallest values by how far they lead

The total is the sum over all pieces of the largest value, minus the sum over all pieces of the smallest value. Look at the largest part. A value is the largest of every piece that lies between the nearest bigger value on its left and the nearest bigger value on its right, and it counts as the largest of exactly those pieces. A monotonic stack finds both nearest bigger values for every value in one pass.

Each value then adds `value * left * right` to the total, where `left` and `right` count the starts and ends it leads. Ties are settled by one side being strict and the other not, so every piece is counted once. The smallest part is the same calculation on the negated list.

Walk through `[2, 5, 1, 4]` for the largest part. Each row gives a value's reach to the left and right, and the number of pieces it leads.

| Value | Left reach | Right reach | Pieces led | Contribution |
|---|---|---|---|---|
| 2 (index 0) | 1 | 1 | 1 | 2 |
| 5 (index 1) | 2 | 3 | 6 | 30 |
| 1 (index 2) | 1 | 1 | 1 | 1 |
| 4 (index 3) | 2 | 1 | 2 | 8 |

The largest part sums to 41. The smallest part sums to 19, so the total is 22.

This is O(n) time and O(n) space, two monotonic stacks plus the weight arrays.
