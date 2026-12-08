You are given an array `nums` that holds only the values 0, 1 and 2.

A subsequence is special when it is made of one or more 0s, then one or more 1s, then one or more 2s, and nothing else. A subsequence keeps the order of the values it picks, and it may skip any values in the array.

Return the number of special subsequences of `nums`. Two subsequences are different when they use different sets of positions, even if they spell the same values. The number can get huge, so reduce it modulo `10^9 + 7` before returning it.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 2`
