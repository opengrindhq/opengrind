You are given a list of whole numbers, `nums`. A stretch is one or more neighbouring values, with no gaps.

- A stretch is a steady climb when each value is larger than the one before it.
- A stretch is a steady drop when each value is smaller than the one before it.
- Two equal neighbours are neither a climb nor a drop, so no steady stretch holds both.
- A single value counts as a steady stretch of length 1.

<figure data-figure="question"></figure>

Return the length of the longest stretch that is a steady climb or a steady drop.

## Constraints

- `1 <= nums.length <= 50`
- `0 <= nums[i] <= 50`
