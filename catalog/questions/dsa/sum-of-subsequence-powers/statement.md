You are given an integer array `nums` and an integer `k`.

A group is any choice of `k` entries from `nums`, picked by position. Two groups that hold the same values but come from different positions count as two groups.

The power of a group is the smallest difference between any two of its values. If two of its values are equal, the power is `0`.

<figure data-figure="question"></figure>

Return the sum of the powers of every group of size `k`, taken modulo `10^9 + 7`.

## Constraints

- `2 <= nums.length <= 50`
- `-10^8 <= nums[i] <= 10^8`
- `2 <= k <= nums.length`
