Given a list `nums` of integers and an integer `k`, choose exactly `k` of its elements, keeping their original order, so that every chosen value is at least the one chosen before it. Return the largest possible sum of the chosen values.

Indices start at 0. Skipped elements are allowed anywhere, and the chosen elements don't need to be next to each other. Duplicates and negative values are allowed, and equal neighbours count as non-decreasing.

If no choice of `k` elements in order is non-decreasing, return -1.

## Constraints

- `1 <= nums.length <= 300`
- `1 <= k <= 300`
- `-10^4 <= nums[i] <= 10^4`
