You are given an integer array `nums`. Positions 0, 2, 4, and so on are the even positions. Positions 1, 3, 5, and so on are the odd positions.

Rearrange the values in two steps:

- Sort the values at the even positions into non-decreasing order, so they run from smallest to largest.
- Sort the values at the odd positions into non-increasing order, so they run from largest to smallest.

Each value stays in its own group. A value at an even position never moves to an odd position, and the other way round.

Values may repeat. Return the array after both steps.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
