You are given `k` lists of integers. Each list is sorted in non-decreasing order.

A range `[a, b]` is every number from `a` to `b`, both included. Find the narrowest range that holds at least one number from each of the lists. A range is narrower when `b - a` is smaller. If two ranges have the same width, the one with the smaller `a` wins.

Return the chosen range as `[a, b]`.

## Constraints

- `nums.length == k`
- `1 <= k <= 3500`
- `1 <= nums[i].length <= 50`
- `-10^5 <= nums[i][j] <= 10^5`
- Each `nums[i]` is sorted in non-decreasing order.
