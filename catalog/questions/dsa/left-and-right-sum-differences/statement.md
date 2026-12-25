You are given a list of integers, `nums`. Each position has two sums:

- The **left sum** adds up the numbers before it.
- The **right sum** adds up the numbers after it.

The number at the position itself is in neither sum. A side with no numbers has a sum of 0.

<figure data-figure="question"></figure>

Return a list `ans` of the same length. `ans[i]` is the absolute difference between the left sum and the right sum at position `i`: how far apart they are, never negative. Positions count from 0.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 100000`
