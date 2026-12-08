You are given an array `nums` of `n` integers and an integer `k`.

For every subarray (a run of neighbouring elements) whose length is at most `k`, take the bitwise AND of its elements. Then take the bitwise XOR of all those AND results.

Return that XOR. Each subarray counts once, by its position, even when two subarrays hold the same values. A subarray of length 1 counts too.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= k <= nums.length`
- `0 <= nums[i] <= 10^9`
