You are given an array of integers `nums` and an integer `k`.

Pick a non-empty subsequence of `nums`. A subsequence keeps the original order and may skip any values. For every two picked values at positions `i < j` that sit next to each other in the subsequence, the gap `j - i` must be at most `k`.

Return the largest possible sum of the picked values.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
