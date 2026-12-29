You are given an array of integers `nums`. A subarray is a block of neighbouring values in it.

A subarray is **alternating** when it has at least two values and its steps take turns: up by exactly 1, down by exactly 1, up by exactly 1, and so on. The first step must go up. So `[3, 4, 3, 4]` is alternating, but `[3, 4, 5]` and `[4, 3, 4]` are not.

<figure data-figure="question"></figure>

Return the length of the longest alternating subarray, or `-1` if there is none.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 10^4`
