You are given an array `nums` of positive integers.

Call a contiguous part of `nums` pleasant when no two of its entries, sitting at different positions, have a binary digit set in common. Equivalently, the bitwise AND of any two such entries is zero. A single entry is always pleasant.

Return the length of the longest pleasant part of `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
