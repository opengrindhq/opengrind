You are given an array `nums`. Keep applying the operation below until the array is non-decreasing, meaning every element is at least as large as the one before it.

The operation:

- Find the adjacent pair with the smallest sum. If several pairs share that smallest sum, use the leftmost of them.
- Replace that pair with one element equal to their sum. The array becomes one element shorter.

If the array is already non-decreasing, no operation is applied.

Return the number of operations applied.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
