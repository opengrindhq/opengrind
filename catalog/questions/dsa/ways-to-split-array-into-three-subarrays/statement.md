You are given a list `nums` of non-negative whole numbers. Split it into three pieces: left, middle and right. Each piece is a non-empty run of neighbouring numbers. The left piece comes first, then the middle, then the right, and together they cover the whole list.

A split is good when both of these hold:

- the sum of the left piece is at most the sum of the middle piece;
- the sum of the middle piece is at most the sum of the right piece.

<figure data-figure="question"></figure>

Two splits are different when the left piece or the middle piece ends at a different position. Return how many good splits there are, modulo 10^9 + 7. If there are none, return 0.

## Constraints

- `3 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^4`
