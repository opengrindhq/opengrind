You are given a list of integers, `nums`. At any position, compare two totals: the numbers before it, and the numbers after it. The number at the position itself belongs to neither side.

<figure data-figure="question"></figure>

An empty side has a total of 0. So the first position has a left total of 0, and the last position has a right total of 0.

Return the leftmost position where the two totals are equal, or -1 if there is none. Positions count from 0.

## Constraints

- `1 <= nums.length <= 10^4`
- `-1000 <= nums[i] <= 1000`
