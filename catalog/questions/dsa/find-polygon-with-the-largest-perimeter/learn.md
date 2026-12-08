## Pattern

Greedy prefix extension on a sorted array combined with running prefix sums.

## Key insight

If an element `x` is the longest side of a polygon, taking all smaller elements maximizes the remaining sum and the perimeter without increasing `x`. Sorting the array turns the problem into finding the longest valid prefix, which can be tracked with a single running sum.

## Questions that lead there

1. What geometric inequality decides if `k` side lengths can form a closed polygon?
2. If you fix the longest side `x`, why is it always optimal to include every smaller positive side available?
3. In what order should you inspect candidate longest sides?
4. How can you check if the sum of all smaller sides exceeds the current side in `O(1)` time?
5. How does sorting guarantee that any valid prefix contains at least 3 sides?

## Traps

- **Restricting to triangles.** Assuming only 3 sides can form the polygon. Caught by `many-small-trap`.
- **Degenerate flat triangles.** Allowing the sum of smaller sides to equal the longest side instead of strictly exceeding it. Caught by `flat-trap`.
- **Integer overflow.** Summing values up to 1,000,000,000 exceeds 32-bit signed integers. Caught by `overflow-check`.
- **No valid polygon.** Forgetting to return negative one when no prefix satisfies the condition. Caught by `powers-of-two-no-answer`.

## Prerequisites

- Polygon inequality theorem (generalized triangle inequality).
- Prefix sums and running totals.
- 64-bit integer representation.
