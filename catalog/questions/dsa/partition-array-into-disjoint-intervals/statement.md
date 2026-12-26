You are given an array `nums`. Cut it once, into a left part and a right part. Each part must hold at least one value.

A cut is good when every value in the left part is less than or equal to every value in the right part. Equal values may sit on both sides.

<figure data-figure="question"></figure>

Return the length of the left part for the good cut with the shortest left part. The input always has at least one good cut.

## Constraints

- `2 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
- At least one good cut exists.
