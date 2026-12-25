You are given two lists of integers, `nums` and `index`, of the same length. Together they make pairs: the value `nums[i]` and its position `index[i]`. Positions count from 0.

Start with an empty target list. Go through the pairs from left to right, and put each value into the target at its position. The value already at that position, and every value after it, moves one place to the right.

Return the target after the last pair. Every position is valid: it is never past the end of the target at that moment.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `index.length == nums.length`
- `0 <= nums[i] <= 100`
- `0 <= index[i] <= i`
